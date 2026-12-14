using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface IProductoRepository
{
    Task<IReadOnlyList<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino,
        CancellationToken cancellationToken = default);
}
