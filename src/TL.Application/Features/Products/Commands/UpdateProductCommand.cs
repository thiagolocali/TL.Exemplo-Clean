using TL.Application.Common.Behaviors;
using TL.Application.Common.Exceptions;
using TL.Domain.Entities;
using TL.Domain.Interfaces;
using MediatR;

namespace TL.Application.Features.Products.Commands;

// ─── Command ───────────────────────────────────────────────────────────────────

public record UpdateProductCommand(
    string Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Category
) : IRequest<UpdateProductResponse>;

// ─── Response (carrega entidade para publicação de eventos) ────────────────────

public record UpdateProductResponse(ProductResponse Data, Product Entity) : IHaveDomainEntities
{
    public IEnumerable<BaseEntity> GetEntities() => [Entity];
}

// ─── Handler ───────────────────────────────────────────────────────────────────

public class UpdateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<UpdateProductCommand, UpdateProductResponse>
{
    public async Task<UpdateProductResponse> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        product.Update(request.Name, request.Description, request.Price, request.StockQuantity, request.Category);

        await repository.UpdateAsync(product, cancellationToken);

        return new UpdateProductResponse(ProductMapper.ToResponse(product), product);
    }
}
