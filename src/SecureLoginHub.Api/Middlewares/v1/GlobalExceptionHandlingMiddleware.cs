using System.Net;
using System.Text.Json;
using SecureLoginHub.Domain.Dto.v1;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Api.Middlewares.v1;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = exception switch
        {
            NotFoundBusinessException => (HttpStatusCode.NotFound, new ErrorResponse("not_found", exception.Message)),
            ConflictBusinessException => (HttpStatusCode.Conflict, new ErrorResponse("conflict", exception.Message)),
            UnauthorizedBusinessException => (HttpStatusCode.Unauthorized, new ErrorResponse("unauthorized", exception.Message)),
            ForbiddenBusinessException => (HttpStatusCode.Forbidden, new ErrorResponse("forbidden", exception.Message)),
            BusinessRuleException => (HttpStatusCode.UnprocessableEntity, new ErrorResponse("business_rule", exception.Message)),
            DomainException => (HttpStatusCode.BadRequest, new ErrorResponse("domain_error", exception.Message)),
            _ => (HttpStatusCode.InternalServerError, new ErrorResponse("internal_error", "An unexpected error occurred"))
        };

        context.Response.StatusCode = (int)response.Item1;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(response.Item2));
    }
}
