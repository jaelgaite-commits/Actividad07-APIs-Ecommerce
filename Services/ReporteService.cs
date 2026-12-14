using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Services;

public class ReporteService : IReporteService
{
    private readonly IReporteRepository _reporteRepository;

    public ReporteService(IReporteRepository reporteRepository) => _reporteRepository = reporteRepository;

    public Task<ResumenEcommerceDto> ObtenerResumenAsync(CancellationToken cancellationToken = default)
        => _reporteRepository.ObtenerResumenAnaliticoAsync(cancellationToken);
}
