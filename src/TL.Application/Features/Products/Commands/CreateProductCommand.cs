using TL.Application.Common.Exceptions;
using TL.Domain.Entities;
using TL.Domain.Interfaces;
using MediatR;

namespace TL.Application.Features.Products.Commands;

// ─── Command ───────────────────────────────────────────────────────────────────

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category,
    string Sku
) : IRequest<CreateProductResponse>;

// ─── Handler ───────────────────────────────────────────────────────────────────

public class CreateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    public async Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var skuExists = await repository.SkuExistsAsync(request.Sku, cancellationToken: cancellationToken);

        if (skuExists)
            throw new ConflictException($"Já existe um produto com o SKU '{request.Sku}'.");

        var product = Product.Create(
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Category,
            request.Sku
        );

        await repository.AddAsync(product, cancellationToken);

        return new CreateProductResponse(product.Id, product.Sku, product.Name, product);
    }
}
