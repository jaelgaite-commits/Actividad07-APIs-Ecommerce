using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly ApplicationDbContext _context;

    public ReporteRepository(ApplicationDbContext context) => _context = context;

    public async Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync(CancellationToken cancellationToken = default)
    {
        var pedidos = _context.Pedidos.AsNoTracking();

        var ingresosTotales = await pedidos.SumAsync(p => (decimal?)p.Total, cancellationToken) ?? 0m;
        var totalPedidos = await pedidos.CountAsync(cancellationToken);

        var topProductos = await _context.DetallesPedido
            .AsNoTracking()
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .OrderByDescending(g => g.Sum(d => d.Cantidad))
            .ThenByDescending(g => g.Sum(d => d.Subtotal))
            .Take(3)
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre,
                g.Sum(d => d.Cantidad),
                g.Sum(d => d.Subtotal)))
            .ToListAsync(cancellationToken);

        var alertasStock = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Nombre)
            .Select(p => new StockCriticoDto(p.Id, p.Nombre, p.Stock))
            .ToListAsync(cancellationToken);

        return new ResumenEcommerceDto(ingresosTotales, totalPedidos, topProductos, alertasStock);
    }
}
