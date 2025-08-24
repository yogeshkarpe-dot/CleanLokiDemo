using Serilog;

namespace WebApi.Middleware;

public sealed class RequestContextMiddleware(RequestDelegate next)
{
    private const string CorrelationHeader = "X-Correlation-Id";

    public async Task Invoke(HttpContext ctx)
    {
        var correlationId = ctx.Request.Headers.TryGetValue(CorrelationHeader, out var id) && !string.IsNullOrWhiteSpace(id)
            ? id.ToString()
            : Guid.NewGuid().ToString("N");

        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            ctx.Response.Headers[CorrelationHeader] = correlationId;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                await next(ctx);
                sw.Stop();
                Log.Information("Handled {Method} {Path} -> {StatusCode} in {Elapsed} ms",
                    ctx.Request.Method, ctx.Request.Path, ctx.Response.StatusCode, sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                sw.Stop();
                Log.Error(ex, "Unhandled error for {Method} {Path} after {Elapsed} ms",
                    ctx.Request.Method, ctx.Request.Path, sw.ElapsedMilliseconds);
                throw;
            }
        }
    }
}