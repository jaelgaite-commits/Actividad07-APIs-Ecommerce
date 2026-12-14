using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/productos")]
[Produces("application/json")]
public class ProductosApiController : ControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public ProductosApiController(ICatalogoService catalogoService) => _catalogoService = catalogoService;

    /// <summary>
    /// Servicio 1: Catálogo inteligente con filtros dinámicos opcionales y proyección a DTO.
    /// </summary>
    [HttpGet("buscar")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoCatalogoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precioMax,
        [FromQuery] bool? soloDisponibles,
        [FromQuery] string? termino,
        CancellationToken cancellationToken)
    {
        if (categoriaId is <= 0)
            ModelState.AddModelError(nameof(categoriaId), "categoriaId debe ser mayor que 0.");

        if (precioMax is < 0)
            ModelState.AddModelError(nameof(precioMax), "precioMax no puede ser negativo.");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var productos = await _catalogoService.BuscarAsync(
            categoriaId, precioMax, soloDisponibles, termino, cancellationToken);

        return Ok(productos);
    }
}
