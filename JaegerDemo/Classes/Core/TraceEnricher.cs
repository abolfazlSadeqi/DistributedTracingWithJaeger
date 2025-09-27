using System.Diagnostics;

namespace JaegerDemo.Classes.Core;

public static class TraceEnricher
{
    public static void Enrich(Activity? activity)
    {
        if (activity == null) return;

        activity.SetTag("test.env", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
        activity.SetTag("test.service", AppDomain.CurrentDomain.FriendlyName);

        // Propagated CorrelationId
        var correlationId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString();
        activity.SetTag("correlation.id", correlationId);
    }
}
