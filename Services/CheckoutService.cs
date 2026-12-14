using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services;

public class CheckoutService : ICheckoutService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CheckoutService(IPedidoRepository pedidoRepository, IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultadoCheckout> ProcesarPedidoAsync(CrearPedidoDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Items is null || dto.Items.Count == 0)
            return new ResultadoCheckout(StatusCodes.Status400BadRequest, "El pedido debe incluir al menos un ítem.", null);

        var itemsConsolidados = dto.Items
            .GroupBy(i => i.ProductoId)
            .Select(g => new { ProductoId = g.Key, Cantidad = g.Sum(i => i.Cantidad) })
            .ToList();

        if (itemsConsolidados.Any(i => i.Cantidad > 1000))
        {
            return new ResultadoCheckout(
                StatusCodes.Status400BadRequest,
                "La cantidad solicitada por producto no puede superar las 1000 unidades.",
                null);
        }

        await using var transaccion = await _unitOfWork.IniciarTransaccionAsync(cancellationToken);
        try
        {
            var detalles = new List<DetallePedido>();
            var total = 0m;

            foreach (var item in itemsConsolidados)
            {
                var producto = await _pedidoRepository.ObtenerProductoParaActualizarAsync(item.ProductoId, cancellationToken);

                if (producto is null)
                {
                    await transaccion.RollbackAsync(cancellationToken);
                    return new ResultadoCheckout(
                        StatusCodes.Status404NotFound,
                        $"El producto con Id {item.ProductoId} no existe.",
                        null);
                }

                if (producto.Stock < item.Cantidad)
                {
                    await transaccion.RollbackAsync(cancellationToken);
                    return new ResultadoCheckout(
                        StatusCodes.Status409Conflict,
                        $"Stock insuficiente para '{producto.Nombre}'. Stock disponible: {producto.Stock}, cantidad solicitada: {item.Cantidad}.",
                        null);
                }

                // Regla Cero Confianza: el precio unitario siempre se toma de la base de datos, nunca del cliente.
                var precioUnitario = producto.Precio;
                var subtotal = decimal.Round(precioUnitario * item.Cantidad, 2, MidpointRounding.AwayFromZero);

                producto.Stock -= item.Cantidad;

                detalles.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = subtotal
                });

                total += subtotal;
            }

            var pedido = new Pedido
            {
                Fecha = DateTime.UtcNow,
                ClienteNombre = dto.ClienteNombre.Trim(),
                ClienteEmail = dto.ClienteEmail.Trim().ToLowerInvariant(),
                Total = decimal.Round(total, 2, MidpointRounding.AwayFromZero),
                Detalles = detalles
            };

            _pedidoRepository.Agregar(pedido);
            await _unitOfWork.GuardarCambiosAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);

            var confirmacion = new PedidoConfirmadoDto(
                pedido.Id,
                pedido.Fecha,
                pedido.ClienteNombre,
                pedido.Total,
                pedido.Detalles.Sum(d => d.Cantidad));

            return new ResultadoCheckout(StatusCodes.Status201Created, null, confirmacion);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaccion.RollbackAsync(cancellationToken);
            return new ResultadoCheckout(
                StatusCodes.Status409Conflict,
                "No se pudo completar la compra porque el stock de uno de los productos cambió mientras se procesaba el pedido. Intente nuevamente.",
                null);
        }
        catch
        {
            await transaccion.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
