using System.Text.Json;
using AIA.ClaimPayment.H2H.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace AIA.ClaimPayment.H2H.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault() ?? Guid.NewGuid().ToString();
        context.Response.Headers["X-Correlation-ID"] = correlationId;

        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error. CorrelationId: {CorrelationId}, Path: {Path}", correlationId, context.Request.Path);
            await HandleExceptionAsync(context, ex, StatusCodes.Status400BadRequest, ex.ErrorCode);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Not found. CorrelationId: {CorrelationId}, Path: {Path}", correlationId, context.Request.Path);
            await HandleExceptionAsync(context, ex, StatusCodes.Status404NotFound, ex.ErrorCode);
        }
        catch (UnauthorizedException ex)
        {
            _logger.LogWarning(ex, "Unauthorized. CorrelationId: {CorrelationId}, Path: {Path}", correlationId, context.Request.Path);
            await HandleExceptionAsync(context, ex, StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }
        catch (RetryExhaustedException ex)
        {
            _logger.LogError(ex, "Retry exhausted. CorrelationId: {CorrelationId}, Path: {Path}", correlationId, context.Request.Path);
            await HandleExceptionAsync(context, ex, StatusCodes.Status503ServiceUnavailable, ex.ErrorCode);
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "Domain error. CorrelationId: {CorrelationId}, Path: {Path}", correlationId, context.Request.Path);
            await HandleExceptionAsync(context, ex, StatusCodes.Status400BadRequest, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception. CorrelationId: {CorrelationId}, Path: {Path}", correlationId, context.Request.Path);
            await HandleExceptionAsync(context, ex, StatusCodes.Status500InternalServerError, "INTERNAL_ERROR");
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception, int statusCode, string errorCode)
    {
        var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault() ?? string.Empty;

        var response = new
        {
            traceId = correlationId,
            statusCode,
            message = exception.Message,
            errorCode,
            errors = exception is ValidationException ve ? ve.ValidationErrors : (object?)null
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}