using FluentValidation;

namespace TL.Application.Features.Empresas.Commands;

public class CreateEmpresaCommandValidator : AbstractValidator<CreateEmpresaCommand>
{
    public CreateEmpresaCommandValidator()
    {
        RuleFor(x => x.IdEmpresa)
            .GreaterThan(0).WithMessage("O IdEmpresa deve ser maior que zero.");

        RuleFor(x => x.RazaoSocial)
            .NotEmpty().WithMessage("A Razão Social é obrigatória.")
            .MaximumLength(300).WithMessage("A Razão Social deve ter no máximo 300 caracteres.");

        When(x => !string.IsNullOrEmpty(x.Email), () =>
            RuleFor(x => x.Email).EmailAddress().WithMessage("O e-mail informado é inválido."));
    }
}

public class UpdateEmpresaCommandValidator : AbstractValidator<UpdateEmpresaCommand>
{
    public UpdateEmpresaCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("O Id é obrigatório.");

        RuleFor(x => x.RazaoSocial)
            .NotEmpty().WithMessage("A Razão Social é obrigatória.")
            .MaximumLength(300).WithMessage("A Razão Social deve ter no máximo 300 caracteres.");

        When(x => !string.IsNullOrEmpty(x.Email), () =>
            RuleFor(x => x.Email).EmailAddress().WithMessage("O e-mail informado é inválido."));
    }
}
