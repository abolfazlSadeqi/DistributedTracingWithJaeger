using JaegerDemo.Classes.Middleware;

namespace JaegerDemo.Classes.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseTracing(this IApplicationBuilder app)
    {
        app.UseMiddleware<TraceMiddleware>();
        return app;
    }
}
