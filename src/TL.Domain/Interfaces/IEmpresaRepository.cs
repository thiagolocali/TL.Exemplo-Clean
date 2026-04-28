using TL.Domain.Entities;

namespace TL.Domain.Interfaces;

public interface IEmpresaRepository : IRepository<Empresa>
{
    Task<Empresa?> GetByIdEmpresaAsync(int idEmpresa, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Empresa> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<bool> IdEmpresaExistsAsync(int idEmpresa, string? excludeId = null, CancellationToken cancellationToken = default);
}
