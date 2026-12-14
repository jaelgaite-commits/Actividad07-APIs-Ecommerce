using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface IReporteService
{
    Task<ResumenEcommerceDto> ObtenerResumenAsync(CancellationToken cancellationToken = default);
}
