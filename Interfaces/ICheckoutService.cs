using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public record ResultadoCheckout(int CodigoHttp, string? Error, PedidoConfirmadoDto? Pedido);

public interface ICheckoutService
{
    Task<ResultadoCheckout> ProcesarPedidoAsync(CrearPedidoDto dto, CancellationToken cancellationToken = default);
}
