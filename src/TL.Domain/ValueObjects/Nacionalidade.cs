using TL.Domain.Exceptions;

namespace TL.Domain.ValueObjects;

public sealed class Nacionalidade
{
    public string Pais { get; private set; } = null!;

    private Nacionalidade() { }

    public static Nacionalidade Criar(string pais)
    {
        if (string.IsNullOrWhiteSpace(pais))
            throw new DomainException("O país é obrigatório.");

        return new Nacionalidade { Pais = pais.Trim() };
    }

    public override string ToString() => Pais;
}
