using TL.Domain.Interfaces;
using MongoDB.Driver;

namespace TL.Infrastructure.Persistence.Context;

/// <summary>
/// Implementação de IUnitOfWork com suporte a transações MongoDB (replica set / Atlas).
/// Use em handlers que precisam de atomicidade entre múltiplas collections.
/// </summary>
public sealed class MongoUnitOfWork(IMongoClient mongoClient) : IUnitOfWork
{
    private IClientSessionHandle? _session;

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _session = await mongoClient.StartSessionAsync(cancellationToken: cancellationToken);
        _session.StartTransaction();
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_session is null)
            throw new InvalidOperationException("Nenhuma transação ativa. Chame BeginTransactionAsync primeiro.");

        await _session.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_session is not null)
            await _session.AbortTransactionAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_session is not null)
        {
            _session.Dispose();
            _session = null;
        }
        await ValueTask.CompletedTask;
    }
}
