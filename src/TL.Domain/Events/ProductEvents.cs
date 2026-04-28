namespace TL.Domain.Events;

public record ProductCriadoEvent(string ProductId, string Sku, string Name) : BaseDomainEvent;
public record ProductAtualizadoEvent(string ProductId, string Name) : BaseDomainEvent;
public record ProductRemovidoEvent(string ProductId) : BaseDomainEvent;
public record EstoqueAdicionadoEvent(string ProductId, int Quantidade, int NovoTotal) : BaseDomainEvent;
public record EstoqueRemovidoEvent(string ProductId, int Quantidade, int NovoTotal) : BaseDomainEvent;
