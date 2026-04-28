using TL.Application.Common.Behaviors;
using TL.Domain.Entities;

namespace TL.Application.Features.Products.Commands;

// ─── Requests ──────────────────────────────────────────────────────────────────

public record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category,
    string Sku
);

public record UpdateProductRequest(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category
);

// ─── Responses ─────────────────────────────────────────────────────────────────

public record ProductResponse(
    string Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category,
    string Sku,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

/// <summary>
/// Implementa IHaveDomainEntities para que o DomainEventDispatcherBehavior
/// publique os eventos gerados pela entidade após a persistência.
/// </summary>
public record CreateProductResponse(string Id, string Sku, string Name, Product Entity)
    : IHaveDomainEntities
{
    public IEnumerable<BaseEntity> GetEntities() => [Entity];
}
