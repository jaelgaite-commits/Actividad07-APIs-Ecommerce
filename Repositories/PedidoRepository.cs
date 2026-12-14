using EcommerceApi.Data;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context) => _context = context;

    public async Task<Producto?> ObtenerProductoParaActualizarAsync(int productoId, CancellationToken cancellationToken = default)
        => await _context.Productos.FirstOrDefaultAsync(p => p.Id == productoId, cancellationToken);

    public void Agregar(Pedido pedido) => _context.Pedidos.Add(pedido);
}
