using MongoDB.Driver;
using TL.Domain.Entities;
using TL.Domain.Interfaces;
using TL.Infrastructure.Persistence.Context;

namespace TL.Infrastructure.Persistence.Repositories;

public class ClienteRepository(MongoDbContext context)
    : BaseRepository<Cliente>(context, "clientes"), IClienteRepository
{
    public async Task<Cliente?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Cliente>.Filter.And(
            Builders<Cliente>.Filter.Eq(c => c.Email, email.ToLowerInvariant()),
            Builders<Cliente>.Filter.Eq(c => c.IsActive, true)
        );
        return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Cliente?> GetByClienteIdAsync(int clienteId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Cliente>.Filter.Eq(c => c.ClienteId, clienteId);
        return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Cliente> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Cliente>.Filter;
        var filter = filterBuilder.Eq(c => c.IsActive, true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchFilter = filterBuilder.Or(
                filterBuilder.Regex(c => c.Nome, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                filterBuilder.Regex(c => c.Email, new MongoDB.Bson.BsonRegularExpression(search, "i"))
            );
            filter &= searchFilter;
        }

        var totalCount = (int)await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var items = await Collection
            .Find(filter)
            .Sort(Builders<Cliente>.Sort.Descending(c => c.CreatedAt))
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (items.AsReadOnly(), totalCount);
    }

    public async Task<bool> EmailExistsAsync(string email, string? excludeId = null, CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Cliente>.Filter;
        var filter = filterBuilder.And(
            filterBuilder.Eq(c => c.Email, email.ToLowerInvariant()),
            filterBuilder.Eq(c => c.IsActive, true)
        );

        if (!string.IsNullOrEmpty(excludeId))
            filter &= filterBuilder.Ne(c => c.Id, excludeId);

        return await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken) > 0;
    }
}
