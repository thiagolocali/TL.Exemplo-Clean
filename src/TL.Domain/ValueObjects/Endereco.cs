using TL.Domain.Exceptions;

namespace TL.Domain.ValueObjects;

public sealed class Endereco
{
    public string Rua { get; private set; } = null!;
    public string Cidade { get; private set; } = null!;

    private Endereco() { }

    public static Endereco Criar(string rua, string cidade)
    {
        if (string.IsNullOrWhiteSpace(rua))
            throw new DomainException("A rua é obrigatória.");
        if (string.IsNullOrWhiteSpace(cidade))
            throw new DomainException("A cidade é obrigatória.");

        return new Endereco { Rua = rua.Trim(), Cidade = cidade.Trim() };
    }

    public override string ToString() => $"{Rua}, {Cidade}";
}
