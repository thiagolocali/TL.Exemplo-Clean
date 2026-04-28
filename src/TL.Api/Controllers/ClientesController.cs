using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TL.Application.Common.Models;
using TL.Application.Features.Clientes.Commands;
using TL.Application.Features.Clientes.Queries;

namespace TL.Api.Controllers;

/// <summary>
/// Gerenciamento de Clientes
/// </summary>
[ApiVersion("1.0")]
public class ClientesController : ApiControllerBase
{
    /// <summary>
    /// Retorna clientes paginados com suporte a busca (nome ou e-mail)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<ClienteResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetClientesPagedQuery(page, pageSize, search), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Retorna um cliente pelo Id interno (MongoDB ObjectId)
    /// </summary>
    [HttpGet("{id}", Name = nameof(GetClienteById))]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClienteById(string id, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetClienteByIdQuery(id), cancellationToken);
        return OkResult(result);
    }

    /// <summary>
    /// Cria um novo cliente
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateClienteResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateClienteRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateClienteCommand(
            request.ClienteId,
            request.Nome,
            request.Email,
            request.Endereco,
            request.Nacionalidade,
            request.DataNascimento
        );

        var result = await Mediator.Send(command, cancellationToken);

        return CreatedResult(nameof(GetClienteById), new { id = result.Id }, result, "Cliente criado com sucesso.");
    }

    /// <summary>
    /// Atualiza um cliente existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ClienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateClienteRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateClienteCommand(
            id,
            request.Nome,
            request.Email,
            request.Endereco,
            request.Nacionalidade,
            request.DataNascimento
        );

        var result = await Mediator.Send(command, cancellationToken);

        return OkResult(result.Data, "Cliente atualizado com sucesso.");
    }

    /// <summary>
    /// Remove um cliente (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new DeleteClienteCommand(id), cancellationToken);
        return NoContentResult();
    }
}
