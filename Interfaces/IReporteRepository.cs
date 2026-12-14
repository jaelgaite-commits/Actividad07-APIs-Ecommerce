using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface IReporteRepository
{
    Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync(CancellationToken cancellationToken = default);
}
