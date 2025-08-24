using System.Net;
using System.Text.Json;
using Serilog;

namespace WebApi.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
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

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        // Default to 500 Internal Server Error
        var statusCode = (int)HttpStatusCode.InternalServerError;
        var title = "An unexpected error occurred";
        string detail = string.Empty;

        // Example: Map known exception types to status codes
        switch (ex)
        {
            case UnauthorizedAccessException:
                statusCode = (int)HttpStatusCode.Unauthorized;
                title = "Unauthorized access";
                break;

            case ArgumentException:
                statusCode = (int)HttpStatusCode.BadRequest;
                title = "Invalid argument provided";
                detail = ex.Message;
                break;

                // Add more domain-specific exceptions here if needed
        }

        // Log error with correlation
        var correlationId = context.Response.Headers["X-Correlation-Id"].FirstOrDefault()
                            ?? context.TraceIdentifier;

        Log.Error(ex,
            "Request failed with {StatusCode}. CorrelationId: {CorrelationId}, Path: {Path}, Method: {Method}",
            statusCode, correlationId, context.Request.Path, context.Request.Method);

        // Prepare Problem Details response (RFC 7807)
        var problem = new
        {
            type = $"https://httpstatuses.com/{statusCode}",
            title,
            status = statusCode,
            detail, // empty for prod (to avoid leaking internals)
            correlationId
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, options));
    }
}