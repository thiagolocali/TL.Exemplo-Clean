using TL.Domain.Entities;

namespace TL.Domain.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<Cliente?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Cliente?> GetByClienteIdAsync(int clienteId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Cliente> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, string? excludeId = null, CancellationToken cancellationToken = default);
}
