using TL.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TL.Api.Controllers;

/// <summary>
/// Base para todos os controllers da API.
/// [Authorize] garante que todos os endpoints exijam JWT válido por padrão.
/// Para endpoints públicos (ex: login, health), use [AllowAnonymous] no controller ou action.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult OkResult<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected IActionResult CreatedResult<T>(string routeName, object routeValues, T data, string? message = null) =>
        CreatedAtRoute(routeName, routeValues, ApiResponse<T>.Ok(data, message));

    protected IActionResult NoContentResult() => NoContent();

    protected IActionResult NotFoundResult(string message) =>
        NotFound(ApiResponse.Fail(message, "Recurso não encontrado"));

    protected IActionResult BadRequestResult(string message) =>
        BadRequest(ApiResponse.Fail(message, "Requisição inválida"));
}
