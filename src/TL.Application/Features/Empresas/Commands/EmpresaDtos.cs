using TL.Application.Common.Behaviors;
using TL.Domain.Entities;

namespace TL.Application.Features.Empresas.Commands;

// ─── Requests ──────────────────────────────────────────────────────────────────

public record CreateEmpresaRequest(
    int IdEmpresa,
    string RazaoSocial,
    string? Cnpj = null,
    string? Email = null
);

public record UpdateEmpresaRequest(
    string RazaoSocial,
    string? Cnpj = null,
    string? Email = null
);

// ─── Responses ─────────────────────────────────────────────────────────────────

public record EmpresaResponse(
    string Id,
    int IdEmpresa,
    string RazaoSocial,
    string? Cnpj,
    string? Email,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateEmpresaResponse(string Id, int IdEmpresa, string RazaoSocial, Empresa Entity)
    : IHaveDomainEntities
{
    public IEnumerable<BaseEntity> GetEntities() => [Entity];
}
