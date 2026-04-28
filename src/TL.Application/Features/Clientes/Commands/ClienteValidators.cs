using FluentValidation;

namespace TL.Application.Features.Clientes.Commands;

public class CreateClienteCommandValidator : AbstractValidator<CreateClienteCommand>
{
    public CreateClienteCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0).WithMessage("O ClienteId deve ser maior que zero.");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail informado é inválido.");

        RuleFor(x => x.Endereco).NotNull().WithMessage("O endereço é obrigatório.");
        RuleFor(x => x.Endereco.Rua).NotEmpty().WithMessage("A rua é obrigatória.");
        RuleFor(x => x.Endereco.Cidade).NotEmpty().WithMessage("A cidade é obrigatória.");

        RuleFor(x => x.Nacionalidade).NotNull().WithMessage("A nacionalidade é obrigatória.");
        RuleFor(x => x.Nacionalidade.Pais).NotEmpty().WithMessage("O país é obrigatório.");
    }
}

public class UpdateClienteCommandValidator : AbstractValidator<UpdateClienteCommand>
{
    public UpdateClienteCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("O Id é obrigatório.");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail informado é inválido.");

        RuleFor(x => x.Endereco).NotNull().WithMessage("O endereço é obrigatório.");
        RuleFor(x => x.Endereco.Rua).NotEmpty().WithMessage("A rua é obrigatória.");
        RuleFor(x => x.Endereco.Cidade).NotEmpty().WithMessage("A cidade é obrigatória.");

        RuleFor(x => x.Nacionalidade).NotNull().WithMessage("A nacionalidade é obrigatória.");
        RuleFor(x => x.Nacionalidade.Pais).NotEmpty().WithMessage("O país é obrigatório.");
    }
}
