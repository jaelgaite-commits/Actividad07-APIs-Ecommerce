using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface ICatalogoService
{
    Task<IReadOnlyList<ProductoCatalogoDto>> BuscarAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino,
        CancellationToken cancellationToken = default);
}
