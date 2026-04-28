namespace TL.Domain.Events;

public record EmpresaCriadaEvent(string EmpresaId, int IdEmpresa, string RazaoSocial) : BaseDomainEvent;
public record EmpresaAtualizadaEvent(string EmpresaId, string RazaoSocial) : BaseDomainEvent;
public record EmpresaDesativadaEvent(string EmpresaId, string RazaoSocial) : BaseDomainEvent;
