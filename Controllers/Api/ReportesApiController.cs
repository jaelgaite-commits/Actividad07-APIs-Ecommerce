using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/reportes")]
[Produces("application/json")]
public class ReportesApiController : ControllerBase
{
    private readonly IReporteService _reporteService;

    public ReportesApiController(IReporteService reporteService) => _reporteService = reporteService;

    /// <summary>
    /// Servicio 3: Analítica de ventas e inventario crítico (solo lectura).
    /// </summary>
    [HttpGet("resumen-ecommerce")]
    [ProducesResponseType(typeof(ResumenEcommerceDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ResumenEcommerce(CancellationToken cancellationToken)
    {
        var resumen = await _reporteService.ObtenerResumenAsync(cancellationToken);
        return Ok(resumen);
    }
}
