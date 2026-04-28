namespace TL.Domain.Events;

public record ClienteCriadoEvent(string ClienteId, int ClienteExternoId, string Nome, string Email) : BaseDomainEvent;
public record ClienteAtualizadoEvent(string ClienteId, string Nome, string Email) : BaseDomainEvent;
public record ClienteDesativadoEvent(string ClienteId, string Nome) : BaseDomainEvent;
