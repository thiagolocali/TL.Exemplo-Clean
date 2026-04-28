using MongoDB.Driver;
using TL.Domain.Entities;
using TL.Domain.Interfaces;
using TL.Infrastructure.Persistence.Context;

namespace TL.Infrastructure.Persistence.Repositories;

public class EmpresaRepository(MongoDbContext context)
    : BaseRepository<Empresa>(context, "empresas"), IEmpresaRepository
{
    public async Task<Empresa?> GetByIdEmpresaAsync(int idEmpresa, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Empresa>.Filter.Eq(e => e.IdEmpresa, idEmpresa);
        return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Empresa> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Empresa>.Filter;
        var filter = filterBuilder.Eq(e => e.IsActive, true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchFilter = filterBuilder.Regex(
                e => e.RazaoSocial, new MongoDB.Bson.BsonRegularExpression(search, "i"));
            filter &= searchFilter;
        }

        var totalCount = (int)await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var items = await Collection
            .Find(filter)
            .Sort(Builders<Empresa>.Sort.Descending(e => e.CreatedAt))
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (items.AsReadOnly(), totalCount);
    }

    public async Task<bool> IdEmpresaExistsAsync(int idEmpresa, string? excludeId = null, CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Empresa>.Filter;
        var filter = filterBuilder.And(
            filterBuilder.Eq(e => e.IdEmpresa, idEmpresa),
            filterBuilder.Eq(e => e.IsActive, true)
        );

        if (!string.IsNullOrEmpty(excludeId))
            filter &= filterBuilder.Ne(e => e.Id, excludeId);

        return await Collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken) > 0;
    }
}
