using TL.Domain.Entities;
using TL.Domain.Interfaces;
using TL.Infrastructure.Persistence.Context;
using MongoDB.Driver;

namespace TL.Infrastructure.Persistence.Repositories;

public abstract class BaseRepository<T>(MongoDbContext context, string collectionName) : IRepository<T>
    where T : BaseEntity
{
    protected readonly IMongoCollection<T> Collection = context.GetCollection<T>(collectionName);

    public async Task<T?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.And(
            Builders<T>.Filter.Eq(e => e.Id, id),
            Builders<T>.Filter.Eq(e => e.IsActive, true)
        );
        return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.Eq(e => e.IsActive, true);
        var result = await Collection.Find(filter).ToListAsync(cancellationToken);
        return result.AsReadOnly();
    }

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Collection.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.Eq(e => e.Id, entity.Id);
        await Collection.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.And(
            Builders<T>.Filter.Eq(e => e.Id, id),
            Builders<T>.Filter.Eq(e => e.IsActive, true)
        );
        return await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken) > 0;
    }
}
