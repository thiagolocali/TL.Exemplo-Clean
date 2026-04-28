using TL.Domain.Entities;

namespace TL.Application.Features.Products.Commands;

/// <summary>
/// Mapper estático para Product → ProductResponse.
/// Centraliza a construção do DTO — consistente com ClienteMapper e EmpresaMapper.
/// </summary>
internal static class ProductMapper
{
    public static ProductResponse ToResponse(Product p) => new(
        p.Id, p.Name, p.Description, p.Price,
        p.StockQuantity, p.Category, p.Sku,
        p.IsActive, p.CreatedAt, p.UpdatedAt
    );
}
