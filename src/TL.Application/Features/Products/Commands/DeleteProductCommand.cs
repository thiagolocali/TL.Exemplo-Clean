using TL.Application.Common.Behaviors;
using TL.Application.Common.Exceptions;
using TL.Domain.Entities;
using TL.Domain.Interfaces;
using MediatR;

namespace TL.Application.Features.Products.Commands;

// ─── Command ───────────────────────────────────────────────────────────────────

/// <summary>
/// Implementa IHaveDomainEntities: o behavior vai publicar ProductRemovidoEvent
/// que a entidade adiciona ao chamar Delete().
/// Usa class (não record) pois carrega estado mutável (_entity) para transporte de eventos.
/// </summary>
public class DeleteProductCommand(string Id) : IRequest, IHaveDomainEntities
{
    public string Id { get; } = Id;

    private Product? _entity;

    internal void SetEntity(Product entity) => _entity = entity;

    public IEnumerable<BaseEntity> GetEntities() =>
        _entity is not null ? [_entity] : [];
}

// ─── Handler ───────────────────────────────────────────────────────────────────

public class DeleteProductCommandHandler(IProductRepository repository)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        product.Delete();
        request.SetEntity(product);

        await repository.UpdateAsync(product, cancellationToken);
    }
}
