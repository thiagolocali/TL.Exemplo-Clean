using TL.Application.Common.Exceptions;
using TL.Application.Common.Models;
using TL.Application.Features.Products.Commands;
using TL.Domain.Interfaces;
using MediatR;

namespace TL.Application.Features.Products.Queries;

// ─── Get By Id ─────────────────────────────────────────────────────────────────

public record GetProductByIdQuery(string Id) : IRequest<ProductResponse>;

public class GetProductByIdQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Product", request.Id);

        return ProductMapper.ToResponse(product);
    }
}

// ─── Get Paged ─────────────────────────────────────────────────────────────────

public record GetProductsPagedQuery(int Page = 1, int PageSize = 10, string? Search = null)
    : IRequest<PaginatedResult<ProductResponse>>;

public class GetProductsPagedQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductsPagedQuery, PaginatedResult<ProductResponse>>
{
    public async Task<PaginatedResult<ProductResponse>> Handle(GetProductsPagedQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await repository.GetPagedAsync(request.Page, request.PageSize, request.Search, cancellationToken);

        var mapped = items.Select(ProductMapper.ToResponse).ToList();

        return PaginatedResult<ProductResponse>.Create(mapped, request.Page, request.PageSize, totalCount);
    }
}

// ─── Get By Category ───────────────────────────────────────────────────────────

public record GetProductsByCategoryQuery(string Category) : IRequest<IReadOnlyList<ProductResponse>>;

public class GetProductsByCategoryQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductsByCategoryQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<IReadOnlyList<ProductResponse>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var products = await repository.GetByCategoryAsync(request.Category, cancellationToken);

        return products.Select(ProductMapper.ToResponse).ToList().AsReadOnly();
    }
}
