namespace EcommerceApi.Interfaces;

public interface IUnitOfWork
{
    Task<ITransaccionDb> IniciarTransaccionAsync(CancellationToken cancellationToken = default);

    Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default);
}

public interface ITransaccionDb : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);
}
