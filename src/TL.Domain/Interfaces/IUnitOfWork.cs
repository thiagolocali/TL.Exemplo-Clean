namespace TL.Domain.Interfaces;

/// <summary>
/// Abstrai transações atômicas entre múltiplos repositórios.
/// A implementação com MongoDB usa IClientSessionHandle para suportar transações multi-collection.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
