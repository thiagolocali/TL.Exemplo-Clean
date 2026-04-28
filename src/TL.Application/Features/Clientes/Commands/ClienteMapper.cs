using TL.Domain.Entities;

namespace TL.Application.Features.Clientes.Commands;

internal static class ClienteMapper
{
    public static ClienteResponse ToResponse(Cliente c) => new(
        c.Id,
        c.ClienteId,
        c.Nome,
        c.Email,
        c.IsActive,
        new EnderecoResponse(c.Endereco.Rua, c.Endereco.Cidade),
        new NacionalidadeResponse(c.Nacionalidade.Pais),
        c.DataNascimento,
        c.CreatedAt,
        c.UpdatedAt
    );
}
