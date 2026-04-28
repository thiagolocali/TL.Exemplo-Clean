using MediatR;
using TL.Domain.Entities;

namespace TL.Application.Common.Behaviors;

/// <summary>
/// Pipeline behavior que publica Domain Events após cada Command ser tratado com sucesso.
///
/// Estratégia: os handlers expõem as entidades modificadas via IHaveDomainEntities.
/// O behavior coleta os eventos, limpa a lista nas entidades e os publica via MediatR.
/// Isso garante que os eventos sejam publicados APÓS a persistência.
///
/// Para Commands simples que não retornam entidades, implemente IHaveDomainEntities
/// no próprio Command ou use um campo estático de entidades coletadas pelo handler.
/// </summary>
public sealed class DomainEventDispatcherBehavior<TRequest, TResponse>(IMediator mediator)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next();

        if (response is IHaveDomainEntities entityContainer)
        {
            await DispatchAndClearEvents(entityContainer.GetEntities(), cancellationToken);
        }
        else if (request is IHaveDomainEntities requestContainer)
        {
            await DispatchAndClearEvents(requestContainer.GetEntities(), cancellationToken);
        }

        return response;
    }

    private async Task DispatchAndClearEvents(
        IEnumerable<BaseEntity> entities,
        CancellationToken cancellationToken)
    {
        var entityList = entities.ToList();
        var events     = entityList.SelectMany(e => e.DomainEvents).ToList();

        foreach (var entity in entityList)
            entity.ClearDomainEvents();

        foreach (var domainEvent in events)
            await mediator.Publish(domainEvent, cancellationToken);
    }
}

/// <summary>
/// Implementada pelo Command (quando a entidade é conhecida antes do handler rodar)
/// ou pela Response (quando a entidade é criada/alterada dentro do handler).
///
/// Exemplo em Command:
///   public record DeleteClienteCommand(string Id) : IRequest, IHaveDomainEntities { ... }
///
/// Exemplo em Response (mais comum para Create/Update):
///   public record CreateProductResponse(...) : IHaveDomainEntities { ... }
/// </summary>
public interface IHaveDomainEntities
{
    IEnumerable<BaseEntity> GetEntities();
}
