using TL.Domain.Events;
using TL.Domain.Exceptions;
using TL.Domain.ValueObjects;

namespace TL.Domain.Entities;

public class Cliente : BaseEntity
{
    public int ClienteId { get; private set; }
    public string Nome { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public Endereco Endereco { get; private set; } = null!;
    public Nacionalidade Nacionalidade { get; private set; } = null!;
    public DateTime? DataNascimento { get; private set; }

    private Cliente() { }

    public static Cliente Criar(
        int clienteId,
        string nome,
        string email,
        Endereco endereco,
        Nacionalidade nacionalidade,
        DateTime? dataNascimento = null)
    {
        ValidarEmail(email);

        var cliente = new Cliente
        {
            ClienteId     = clienteId,
            Nome          = nome.Trim(),
            Email         = email.Trim().ToLowerInvariant(),
            Endereco      = endereco,
            Nacionalidade = nacionalidade,
            DataNascimento = dataNascimento
        };

        cliente.AddDomainEvent(new ClienteCriadoEvent(cliente.Id, cliente.ClienteId, cliente.Nome, cliente.Email));
        return cliente;
    }

    public void Atualizar(
        string nome,
        string email,
        Endereco endereco,
        Nacionalidade nacionalidade,
        DateTime? dataNascimento = null)
    {
        ValidarEmail(email);

        Nome           = nome.Trim();
        Email          = email.Trim().ToLowerInvariant();
        Endereco       = endereco;
        Nacionalidade  = nacionalidade;
        DataNascimento = dataNascimento;
        SetUpdatedAt();

        AddDomainEvent(new ClienteAtualizadoEvent(Id, Nome, Email));
    }

    public void Ativar()
    {
        Activate();
        SetUpdatedAt();
    }

    public void Desativar()
    {
        Deactivate();
        AddDomainEvent(new ClienteDesativadoEvent(Id, Nome));
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("O e-mail é obrigatório.");

        try
        {
            _ = new System.Net.Mail.MailAddress(email);
        }
        catch (FormatException)
        {
            throw new DomainException("O e-mail informado é inválido.");
        }
    }
}
