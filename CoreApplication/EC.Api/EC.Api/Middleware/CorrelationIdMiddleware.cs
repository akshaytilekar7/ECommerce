using EC.Application.Common;
using Serilog.Context;

namespace EC.Api.Middleware;

/// <summary>
/// Reads X-Correlation-Id from the incoming request, or generates one if the client didn't send it.
/// Pushes it into Serilog's LogContext so every log line for this request carries it,
/// sets it on the scoped ICorrelationContext so handlers deep in the call stack can read it without
/// it being threaded through every method parameter, and echoes it back on the response header.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICorrelationContext correlationContext)
    {
        // The caller must send a valid Guid, otherwise we treat it as a new flow and mint one.
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var existing) && Guid.TryParse(existing, out var parsed)
            ? parsed
            : Guid.NewGuid();

        correlationContext.CorrelationId = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId.ToString();
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
