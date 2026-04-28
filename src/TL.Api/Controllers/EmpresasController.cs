using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TL.Application.Common.Models;
using TL.Application.Features.Empresas.Commands;
using TL.Application.Features.Empresas.Queries;

namespace TL.Api.Controllers;

/// <summary>
/// Gerenciamento de Empresas
/// </summary>
[ApiVersion("1.0")]
public class EmpresasController : ApiControllerBase
{
    /// <summary>
    /// Retorna empresas paginadas com suporte a busca por Razão Social
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<EmpresaResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetEmpresasPagedQuery(page, pageSize, search), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Retorna uma empresa pelo Id interno (MongoDB ObjectId)
    /// </summary>
    [HttpGet("{id}", Name = nameof(GetEmpresaById))]
    [ProducesResponseType(typeof(ApiResponse<EmpresaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmpresaById(string id, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetEmpresaByIdQuery(id), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Cria uma nova empresa
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateEmpresaResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEmpresaRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateEmpresaCommand(
            request.IdEmpresa,
            request.RazaoSocial,
            request.Cnpj,
            request.Email
        );

        var result = await Mediator.Send(command, cancellationToken);

        return CreatedResult(nameof(GetEmpresaById), new { id = result.Id }, result, "Empresa criada com sucesso.");
    }

    /// <summary>
    /// Atualiza uma empresa existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<EmpresaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateEmpresaRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateEmpresaCommand(id, request.RazaoSocial, request.Cnpj, request.Email);

        var result = await Mediator.Send(command, cancellationToken);

        return OkResult(result.Data, "Empresa atualizada com sucesso.");
    }

    /// <summary>
    /// Remove uma empresa (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new DeleteEmpresaCommand(id), cancellationToken);
        return NoContentResult();
    }
}
