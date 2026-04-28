using MediatR;
using Microsoft.Extensions.Logging;
using TL.Domain.Events;

namespace TL.Application.Common.EventHandlers;

/// <summary>
/// Handlers de Domain Events de Produto.
/// Cada handler é independente — adicione novos sem modificar o handler original do command.
/// </summary>
public class ProductCriadoEventHandler(ILogger<ProductCriadoEventHandler> logger)
    : INotificationHandler<ProductCriadoEvent>
{
    public Task Handle(ProductCriadoEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[DomainEvent] Produto criado — Id: {Id}, SKU: {Sku}, Nome: {Name} às {OccurredOn}",
            notification.ProductId, notification.Sku, notification.Name, notification.OccurredOn);

        // Aqui você pode: enviar email, publicar em fila (RabbitMQ/SQS), atualizar cache, etc.
        return Task.CompletedTask;
    }
}

public class ProductRemovidoEventHandler(ILogger<ProductRemovidoEventHandler> logger)
    : INotificationHandler<ProductRemovidoEvent>
{
    public Task Handle(ProductRemovidoEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[DomainEvent] Produto removido (soft delete) — Id: {Id} às {OccurredOn}",
            notification.ProductId, notification.OccurredOn);

        return Task.CompletedTask;
    }
}
