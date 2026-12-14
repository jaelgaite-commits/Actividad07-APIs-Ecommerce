using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
[Produces("application/json")]
public class PedidosApiController : ControllerBase
{
    private readonly ICheckoutService _checkoutService;

    public PedidosApiController(ICheckoutService checkoutService) => _checkoutService = checkoutService;

    /// <summary>
    /// Servicio 2: Checkout transaccional con validación de stock y precios calculados en el servidor.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoConfirmadoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var resultado = await _checkoutService.ProcesarPedidoAsync(dto, cancellationToken);

        return resultado.CodigoHttp switch
        {
            StatusCodes.Status201Created => Created($"/api/pedidos/{resultado.Pedido!.PedidoId}", resultado.Pedido),
            StatusCodes.Status404NotFound => NotFound(new { mensaje = resultado.Error }),
            StatusCodes.Status409Conflict => Conflict(new { mensaje = resultado.Error }),
            _ => BadRequest(new { mensaje = resultado.Error })
        };
    }
}
