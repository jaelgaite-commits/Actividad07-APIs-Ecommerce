using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Services;

public class CatalogoService : ICatalogoService
{
    private readonly IProductoRepository _productoRepository;

    public CatalogoService(IProductoRepository productoRepository) => _productoRepository = productoRepository;

    public Task<IReadOnlyList<ProductoCatalogoDto>> BuscarAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino,
        CancellationToken cancellationToken = default)
    {
        var terminoNormalizado = string.IsNullOrWhiteSpace(termino) ? null : termino.Trim();

        return _productoRepository.BuscarCatalogoAsync(
            categoriaId, precioMax, soloDisponibles, terminoNormalizado, cancellationToken);
    }
}
