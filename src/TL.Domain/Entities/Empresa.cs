using TL.Domain.Events;
using TL.Domain.Exceptions;

namespace TL.Domain.Entities;

public class Empresa : BaseEntity
{
    public int IdEmpresa { get; private set; }
    public string RazaoSocial { get; private set; } = null!;
    public string? Cnpj { get; private set; }
    public string? Email { get; private set; }

    private Empresa() { }

    public static Empresa Criar(int idEmpresa, string razaoSocial, string? cnpj = null, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(razaoSocial))
            throw new DomainException("A Razão Social é obrigatória.");

        var empresa = new Empresa
        {
            IdEmpresa   = idEmpresa,
            RazaoSocial = razaoSocial.Trim(),
            Cnpj        = cnpj?.Trim(),
            Email       = email?.Trim().ToLowerInvariant()
        };

        empresa.AddDomainEvent(new EmpresaCriadaEvent(empresa.Id, empresa.IdEmpresa, empresa.RazaoSocial));
        return empresa;
    }

    public void Atualizar(string razaoSocial, string? cnpj = null, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(razaoSocial))
            throw new DomainException("A Razão Social é obrigatória.");

        RazaoSocial = razaoSocial.Trim();
        Cnpj        = cnpj?.Trim();
        Email       = email?.Trim().ToLowerInvariant();
        SetUpdatedAt();

        AddDomainEvent(new EmpresaAtualizadaEvent(Id, RazaoSocial));
    }

    public void Desativar()
    {
        Deactivate();
        AddDomainEvent(new EmpresaDesativadaEvent(Id, RazaoSocial));
    }
}
