using MediatR;
using TL.Application.Common.Behaviors;
using TL.Application.Common.Exceptions;
using TL.Domain.Entities;
using TL.Domain.Interfaces;
using TL.Domain.ValueObjects;

namespace TL.Application.Features.Clientes.Commands;

// ─── Create ────────────────────────────────────────────────────────────────────

public record CreateClienteCommand(
    int ClienteId,
    string Nome,
    string Email,
    EnderecoRequest Endereco,
    NacionalidadeRequest Nacionalidade,
    DateTime? DataNascimento = null
) : IRequest<CreateClienteResponse>;

public class CreateClienteCommandHandler(IClienteRepository repository)
    : IRequestHandler<CreateClienteCommand, CreateClienteResponse>
{
    public async Task<CreateClienteResponse> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
    {
        if (await repository.EmailExistsAsync(request.Email, cancellationToken: cancellationToken))
            throw new ConflictException($"Já existe um cliente com o e-mail '{request.Email}'.");

        if (await repository.GetByClienteIdAsync(request.ClienteId, cancellationToken) is not null)
            throw new ConflictException($"Já existe um cliente com o ClienteId '{request.ClienteId}'.");

        var endereco      = Endereco.Criar(request.Endereco.Rua, request.Endereco.Cidade);
        var nacionalidade = Nacionalidade.Criar(request.Nacionalidade.Pais);

        var cliente = Cliente.Criar(
            request.ClienteId,
            request.Nome,
            request.Email,
            endereco,
            nacionalidade,
            request.DataNascimento
        );

        await repository.AddAsync(cliente, cancellationToken);

        return new CreateClienteResponse(cliente.Id, cliente.ClienteId, cliente.Nome, cliente);
    }
}

// ─── Update ────────────────────────────────────────────────────────────────────

public record UpdateClienteCommand(
    string Id,
    string Nome,
    string Email,
    EnderecoRequest Endereco,
    NacionalidadeRequest Nacionalidade,
    DateTime? DataNascimento = null
) : IRequest<UpdateClienteResponse>;

public record UpdateClienteResponse(ClienteResponse Data, Cliente Entity) : IHaveDomainEntities
{
    public IEnumerable<BaseEntity> GetEntities() => [Entity];
}

public class UpdateClienteCommandHandler(IClienteRepository repository)
    : IRequestHandler<UpdateClienteCommand, UpdateClienteResponse>
{
    public async Task<UpdateClienteResponse> Handle(UpdateClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Cliente), request.Id);

        if (await repository.EmailExistsAsync(request.Email, request.Id, cancellationToken))
            throw new ConflictException($"Já existe um cliente com o e-mail '{request.Email}'.");

        var endereco      = Endereco.Criar(request.Endereco.Rua, request.Endereco.Cidade);
        var nacionalidade = Nacionalidade.Criar(request.Nacionalidade.Pais);

        cliente.Atualizar(request.Nome, request.Email, endereco, nacionalidade, request.DataNascimento);

        await repository.UpdateAsync(cliente, cancellationToken);

        return new UpdateClienteResponse(ClienteMapper.ToResponse(cliente), cliente);
    }
}

// ─── Delete ────────────────────────────────────────────────────────────────────

/// <summary>
/// Usa class (não record) pois carrega estado mutável (_entity) para transporte de eventos de domínio.
/// </summary>
public class DeleteClienteCommand(string Id) : IRequest, IHaveDomainEntities
{
    public string Id { get; } = Id;

    private Cliente? _entity;

    internal void SetEntity(Cliente entity) => _entity = entity;

    public IEnumerable<BaseEntity> GetEntities() =>
        _entity is not null ? [_entity] : [];
}

public class DeleteClienteCommandHandler(IClienteRepository repository)
    : IRequestHandler<DeleteClienteCommand>
{
    public async Task Handle(DeleteClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Cliente), request.Id);

        cliente.Desativar();
        request.SetEntity(cliente);

        await repository.UpdateAsync(cliente, cancellationToken);
    }
}
