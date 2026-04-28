using MediatR;

namespace TL.Domain.Events;

/// <summary>
/// Marker interface para Domain Events.
/// Implementa INotification do MediatR para publicação via pipeline.
/// </summary>
public interface IDomainEvent : INotification
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
