# Melhorias aplicadas — Clean Architecture Review

## Problema 1 (Alta) — IAddressService movida para Application
**Arquivo:** `TL.Application/Common/Interfaces/IAddressService.cs` *(novo)*
- A interface e o record `AddressResult` foram movidos de `TL.Infrastructure` para `TL.Application`
- `TL.Infrastructure/ExternalServices/AddressService.cs` agora apenas implementa o contrato
- `TL.Api/Controllers/AddressController.cs` injeta `IAddressService` do namespace correto

## Problema 2 (Alta) — Domain Events implementados
**Arquivos novos:**
- `TL.Domain/Events/IDomainEvent.cs` — interface base (INotification do MediatR)
- `TL.Domain/Events/BaseDomainEvent.cs` — record abstrato com EventId e OccurredOn
- `TL.Domain/Events/ProductEvents.cs` — eventos de produto
- `TL.Domain/Events/ClienteEvents.cs` — eventos de cliente
- `TL.Domain/Events/EmpresaEvents.cs` — eventos de empresa
- `TL.Application/Common/Behaviors/DomainEventDispatcherBehavior.cs` — publica eventos após handlers
- `TL.Application/Common/EventHandlers/ProductEventHandlers.cs` — handlers de exemplo
- `TL.Application/Common/EventHandlers/ClienteEventHandlers.cs` — handlers de exemplo

**Entidades atualizadas:**
- `BaseEntity` — adicionados `DomainEvents`, `AddDomainEvent()`, `ClearDomainEvents()`
- `Product`, `Cliente`, `Empresa` — disparam eventos em Create/Update/Delete

## Problema 3 (Alta) — IUnitOfWork implementado
**Arquivos novos:**
- `TL.Domain/Interfaces/IUnitOfWork.cs` — contrato em Domain
- `TL.Infrastructure/Persistence/Context/MongoUnitOfWork.cs` — implementação com IClientSessionHandle

## Problema 4 (Média) — EmpresaMapper extraído para arquivo próprio
**Arquivo novo:** `TL.Application/Features/Empresas/Commands/EmpresaMapper.cs`
- Removido da classe `EmpresaCommands.cs` — consistente com `ClienteMapper.cs`

## Problema 5 (Média) — CORS configurável por ambiente
**Arquivo:** `TL.Api/Program.cs`
- Ambiente de desenvolvimento: `AllowAnyOrigin`
- Ambiente de produção: lê origens do `appsettings.json` → `Cors:AllowedOrigins`

**Arquivo:** `TL.Api/appsettings.json`
- Adicionada seção `"Cors": { "AllowedOrigins": [...] }`

## Problema 6 (Média) — Resiliência HTTP (retry + circuit breaker)
**Arquivo:** `TL.Infrastructure/DependencyInjection.cs`
- Clientes `IViaCepClient` e `IExchangeRateClient` recebem `.AddStandardResilienceHandler()`
- Timeout de 10s configurado explicitamente

## Problema 7 (Baixa) — MongoClient como Singleton injetado
**Arquivo:** `TL.Infrastructure/DependencyInjection.cs`
- `IMongoClient` registrado como `Singleton` separado
- `MongoDbContext` recebe `IMongoClient` via injeção (não mais cria `new MongoClient()` internamente)

**Arquivo:** `TL.Infrastructure/Persistence/Context/MongoDbContext.cs`
- Construtor atualizado para receber `IMongoClient` + `MongoDbSettings`

## Próximos passos sugeridos
- **Autenticação:** adicionar JWT Bearer e `[Authorize]` em `ApiControllerBase`
- **Result Pattern:** substituir exceções de fluxo por `Result<T>` nos handlers
- **Testes:** criar projeto `TL.Tests` com xUnit + TestContainers para MongoDB
- **Mapster/AutoMapper:** substituir mappers estáticos manuais por biblioteca dedicada
