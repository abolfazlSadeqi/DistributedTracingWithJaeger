using System.Diagnostics;

namespace JaegerDemo.Classes.Middleware;

public class TraceMiddleware
{
    private readonly RequestDelegate _next;

    public TraceMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString();
        context.Response.Headers["X-Correlation-Id"] = traceId;

        await _next(context);
    }
}
