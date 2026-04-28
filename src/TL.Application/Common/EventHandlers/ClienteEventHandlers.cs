using MediatR;
using Microsoft.Extensions.Logging;
using TL.Domain.Events;

namespace TL.Application.Common.EventHandlers;

public class ClienteCriadoEventHandler(ILogger<ClienteCriadoEventHandler> logger)
    : INotificationHandler<ClienteCriadoEvent>
{
    public Task Handle(ClienteCriadoEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[DomainEvent] Cliente criado — Id: {Id}, Nome: {Nome}, Email: {Email} às {OccurredOn}",
            notification.ClienteId, notification.Nome, notification.Email, notification.OccurredOn);

        return Task.CompletedTask;
    }
}

public class ClienteDesativadoEventHandler(ILogger<ClienteDesativadoEventHandler> logger)
    : INotificationHandler<ClienteDesativadoEvent>
{
    public Task Handle(ClienteDesativadoEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[DomainEvent] Cliente desativado — Id: {Id}, Nome: {Nome} às {OccurredOn}",
            notification.ClienteId, notification.Nome, notification.OccurredOn);

        return Task.CompletedTask;
    }
}
