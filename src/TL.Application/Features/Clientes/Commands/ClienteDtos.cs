using TL.Application.Common.Behaviors;
using TL.Domain.Entities;

namespace TL.Application.Features.Clientes.Commands;

// ─── Value Object Records ───────────────────────────────────────────────────────

public record EnderecoRequest(string Rua, string Cidade);
public record NacionalidadeRequest(string Pais);

// ─── Requests ──────────────────────────────────────────────────────────────────

public record CreateClienteRequest(
    int ClienteId,
    string Nome,
    string Email,
    EnderecoRequest Endereco,
    NacionalidadeRequest Nacionalidade,
    DateTime? DataNascimento = null
);

public record UpdateClienteRequest(
    string Nome,
    string Email,
    EnderecoRequest Endereco,
    NacionalidadeRequest Nacionalidade,
    DateTime? DataNascimento = null
);

// ─── Responses ─────────────────────────────────────────────────────────────────

public record EnderecoResponse(string Rua, string Cidade);
public record NacionalidadeResponse(string Pais);

public record ClienteResponse(
    string Id,
    int ClienteId,
    string Nome,
    string Email,
    bool IsActive,
    EnderecoResponse Endereco,
    NacionalidadeResponse Nacionalidade,
    DateTime? DataNascimento,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateClienteResponse(string Id, int ClienteId, string Nome, Cliente Entity)
    : IHaveDomainEntities
{
    public IEnumerable<BaseEntity> GetEntities() => [Entity];
}
