using System.Diagnostics;

namespace JaegerDemo.Classes.Core;

public static class TracingHelper
{
    public static Activity? StartActivity(
        ActivitySource source,
        string spanName,
        Dictionary<string, object>? tags = null,
        ActivityKind kind = ActivityKind.Server)
    {
        var activity = source.StartActivity(spanName, kind);

        if (activity != null)
        {
            TraceEnricher.Enrich(activity);

            if (tags != null)
                foreach (var tag in tags)
                    activity.SetTag(tag.Key, tag.Value);
        }

        return activity;
    }

    public static void RecordException(Activity? activity, Exception ex)
    {
        if (activity == null) return;

        activity.SetStatus(ActivityStatusCode.Error);
        activity.SetTag("error", true);
        activity.SetTag("exception.type", ex.GetType().FullName);
        activity.SetTag("exception.message", ex.Message);
        activity.SetTag("exception.stacktrace", ex.StackTrace);
    }
}
