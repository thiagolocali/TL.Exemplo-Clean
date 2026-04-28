using TL.Domain.Entities;

namespace TL.Application.Features.Empresas.Commands;

/// <summary>
/// Mapper estático para Empresa → EmpresaResponse.
/// Extraído de EmpresaCommands.cs para respeitar o Single Responsibility Principle.
/// </summary>
internal static class EmpresaMapper
{
    public static EmpresaResponse ToResponse(Empresa e) => new(
        e.Id, e.IdEmpresa, e.RazaoSocial, e.Cnpj, e.Email,
        e.IsActive, e.CreatedAt, e.UpdatedAt
    );
}
