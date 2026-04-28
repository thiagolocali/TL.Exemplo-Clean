using MediatR;
using TL.Application.Common.Behaviors;
using TL.Application.Common.Exceptions;
using TL.Domain.Entities;
using TL.Domain.Interfaces;

namespace TL.Application.Features.Empresas.Commands;

// ─── Create ────────────────────────────────────────────────────────────────────

public record CreateEmpresaCommand(
    int IdEmpresa,
    string RazaoSocial,
    string? Cnpj = null,
    string? Email = null
) : IRequest<CreateEmpresaResponse>;

public class CreateEmpresaCommandHandler(IEmpresaRepository repository)
    : IRequestHandler<CreateEmpresaCommand, CreateEmpresaResponse>
{
    public async Task<CreateEmpresaResponse> Handle(CreateEmpresaCommand request, CancellationToken cancellationToken)
    {
        if (await repository.IdEmpresaExistsAsync(request.IdEmpresa, cancellationToken: cancellationToken))
            throw new ConflictException($"Já existe uma empresa com o IdEmpresa '{request.IdEmpresa}'.");

        var empresa = Empresa.Criar(request.IdEmpresa, request.RazaoSocial, request.Cnpj, request.Email);

        await repository.AddAsync(empresa, cancellationToken);

        return new CreateEmpresaResponse(empresa.Id, empresa.IdEmpresa, empresa.RazaoSocial, empresa);
    }
}

// ─── Update ────────────────────────────────────────────────────────────────────

public record UpdateEmpresaCommand(
    string Id,
    string RazaoSocial,
    string? Cnpj = null,
    string? Email = null
) : IRequest<UpdateEmpresaResponse>;

public record UpdateEmpresaResponse(EmpresaResponse Data, Empresa Entity) : IHaveDomainEntities
{
    public IEnumerable<BaseEntity> GetEntities() => [Entity];
}

public class UpdateEmpresaCommandHandler(IEmpresaRepository repository)
    : IRequestHandler<UpdateEmpresaCommand, UpdateEmpresaResponse>
{
    public async Task<UpdateEmpresaResponse> Handle(UpdateEmpresaCommand request, CancellationToken cancellationToken)
    {
        var empresa = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Empresa), request.Id);

        empresa.Atualizar(request.RazaoSocial, request.Cnpj, request.Email);

        await repository.UpdateAsync(empresa, cancellationToken);

        return new UpdateEmpresaResponse(EmpresaMapper.ToResponse(empresa), empresa);
    }
}

// ─── Delete ────────────────────────────────────────────────────────────────────

/// <summary>
/// Usa class (não record) pois carrega estado mutável (_entity) para transporte de eventos de domínio.
/// </summary>
public class DeleteEmpresaCommand(string Id) : IRequest, IHaveDomainEntities
{
    public string Id { get; } = Id;

    private Empresa? _entity;

    internal void SetEntity(Empresa entity) => _entity = entity;

    public IEnumerable<BaseEntity> GetEntities() =>
        _entity is not null ? [_entity] : [];
}

public class DeleteEmpresaCommandHandler(IEmpresaRepository repository)
    : IRequestHandler<DeleteEmpresaCommand>
{
    public async Task Handle(DeleteEmpresaCommand request, CancellationToken cancellationToken)
    {
        var empresa = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Empresa), request.Id);

        empresa.Desativar();
        request.SetEntity(empresa);

        await repository.UpdateAsync(empresa, cancellationToken);
    }
}
