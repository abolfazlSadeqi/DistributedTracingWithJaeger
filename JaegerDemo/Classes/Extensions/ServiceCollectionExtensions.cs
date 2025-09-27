using JaegerDemo.Classes.Integrations;

namespace JaegerDemo.Classes.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTracing(this IServiceCollection services)
    {
        services.AddTransient<HttpClientTracingHandler>();
        return services;
    }
}

