using TL.Application.Common.Exceptions;
using TL.Application.Common.Models;
using TL.Domain.Exceptions;
using System.Net;
using System.Text.Json;
using ValidationException = TL.Application.Common.Exceptions.ValidationException;

namespace TL.Api.Middlewares;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            ValidationException validationEx => HandleValidationException(validationEx),
            NotFoundException notFoundEx => (HttpStatusCode.NotFound, ApiResponse.Fail(notFoundEx.Message, "Recurso não encontrado")),
            ConflictException conflictEx => (HttpStatusCode.Conflict, ApiResponse.Fail(conflictEx.Message, "Conflito de dados")),
            DomainException domainEx => (HttpStatusCode.BadRequest, ApiResponse.Fail(domainEx.Message, "Erro de domínio")),
            ForbiddenAccessException => (HttpStatusCode.Forbidden, ApiResponse.Fail("Acesso negado.", "Sem permissão")),
            _ => HandleUnexpectedException(exception)
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            logger.LogError(exception, "Erro inesperado: {Message}", exception.Message);
        else
            logger.LogWarning(exception, "Erro tratado [{StatusCode}]: {Message}", (int)statusCode, exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, JsonOptions);
        await context.Response.WriteAsync(json);
    }

    private static (HttpStatusCode, ApiResponse) HandleValidationException(ValidationException ex)
    {
        var errors = ex.Errors.SelectMany(e => e.Value).ToList();
        return (HttpStatusCode.BadRequest, ApiResponse.Fail(errors, "Erro de validação"));
    }

    private static (HttpStatusCode, ApiResponse) HandleUnexpectedException(Exception ex)
    {
        var errorMessage = "Ocorreu um erro interno. Por favor, tente novamente mais tarde.";
        return (HttpStatusCode.InternalServerError, ApiResponse.Fail(errorMessage, "Erro interno do servidor"));
    }
}

public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app) =>
        app.UseMiddleware<GlobalExceptionMiddleware>();
}
