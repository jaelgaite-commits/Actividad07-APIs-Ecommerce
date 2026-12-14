using EcommerceApi.Models;

namespace EcommerceApi.Interfaces;

public interface IPedidoRepository
{
    Task<Producto?> ObtenerProductoParaActualizarAsync(int productoId, CancellationToken cancellationToken = default);

    void Agregar(Pedido pedido);
}
