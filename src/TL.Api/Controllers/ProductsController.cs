using TL.Application.Common.Models;
using TL.Application.Features.Products.Commands;
using TL.Application.Features.Products.Queries;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace TL.Api.Controllers;

/// <summary>
/// Gerenciamento de Produtos
/// </summary>
[ApiVersion("1.0")]
public class ProductsController : ApiControllerBase
{
    /// <summary>
    /// Retorna produtos paginados com suporte a busca
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<ProductResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetProductsPagedQuery(page, pageSize, search), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Retorna um produto pelo ID
    /// </summary>
    [HttpGet("{id}", Name = nameof(GetById))]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetProductByIdQuery(id), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Retorna produtos por categoria
    /// </summary>
    [HttpGet("category/{category}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByCategory(string category, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetProductsByCategoryQuery(category), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Cria um novo produto
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateProductResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Category,
            request.Sku
        );

        var result = await Mediator.Send(command, cancellationToken);

        return CreatedResult(nameof(GetById), new { id = result.Id }, result, "Produto criado com sucesso.");
    }

    /// <summary>
    /// Atualiza um produto existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Category
        );

        var result = await Mediator.Send(command, cancellationToken);

        return OkResult(result.Data, "Produto atualizado com sucesso.");
    }

    /// <summary>
    /// Remove um produto (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new DeleteProductCommand(id), cancellationToken);
        return NoContentResult();
    }
}
