using TL.Domain.Entities;
using TL.Domain.Interfaces;
using TL.Infrastructure.Persistence.Context;
using MongoDB.Driver;

namespace TL.Infrastructure.Persistence.Repositories;

public class ProductRepository(MongoDbContext context)
    : BaseRepository<Product>(context, "products"), IProductRepository
{
    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Product>.Filter.And(
            Builders<Product>.Filter.Eq(p => p.Sku, sku.ToUpperInvariant()),
            Builders<Product>.Filter.Eq(p => p.IsActive, true)
        );
        return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Product>.Filter.And(
            Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression(category, "i")),
            Builders<Product>.Filter.Eq(p => p.IsActive, true)
        );
        var result = await Collection.Find(filter).ToListAsync(cancellationToken);
        return result.AsReadOnly();
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Product>.Filter;
        var filter = filterBuilder.Eq(p => p.IsActive, true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchFilter = filterBuilder.Or(
                filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                filterBuilder.Regex(p => p.Description, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                filterBuilder.Regex(p => p.Sku, new MongoDB.Bson.BsonRegularExpression(search, "i"))
            );
            filter &= searchFilter;
        }

        var totalCount = (int)await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var items = await Collection
            .Find(filter)
            .Sort(Builders<Product>.Sort.Descending(p => p.CreatedAt))
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (items.AsReadOnly(), totalCount);
    }

    public async Task<bool> SkuExistsAsync(string sku, string? excludeId = null, CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Product>.Filter;
        var filter = filterBuilder.And(
            filterBuilder.Eq(p => p.Sku, sku.ToUpperInvariant()),
            filterBuilder.Eq(p => p.IsActive, true)
        );

        if (!string.IsNullOrEmpty(excludeId))
            filter &= filterBuilder.Ne(p => p.Id, excludeId);

        return await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken) > 0;
    }
}
