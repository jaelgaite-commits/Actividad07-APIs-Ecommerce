using EcommerceApi.Data;
using EcommerceApi.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace EcommerceApi.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context) => _context = context;

    public async Task<ITransaccionDb> IniciarTransaccionAsync(CancellationToken cancellationToken = default)
        => new TransaccionDb(await _context.Database.BeginTransactionAsync(cancellationToken));

    public Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    private sealed class TransaccionDb : ITransaccionDb
    {
        private readonly IDbContextTransaction _transaccion;

        public TransaccionDb(IDbContextTransaction transaccion) => _transaccion = transaccion;

        public Task CommitAsync(CancellationToken cancellationToken = default)
            => _transaccion.CommitAsync(cancellationToken);

        public Task RollbackAsync(CancellationToken cancellationToken = default)
            => _transaccion.RollbackAsync(cancellationToken);

        public ValueTask DisposeAsync() => _transaccion.DisposeAsync();
    }
}
