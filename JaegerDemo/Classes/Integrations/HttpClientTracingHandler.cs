using JaegerDemo.Classes.Core;
using System.Diagnostics;

namespace JaegerDemo.Classes.Integrations;

public class HttpClientTracingHandler : DelegatingHandler
{
    public HttpClientTracingHandler(HttpMessageHandler innerHandler) : base(innerHandler) { }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var activity = TracingHelper.StartActivity(
            ActivitySources.Integration,
            $"HttpClient {request.Method} {request.RequestUri}",
            new() { ["http.url"] = request.RequestUri!.ToString(), ["http.method"] = request.Method.Method },
            ActivityKind.Client);

        var response = await base.SendAsync(request, cancellationToken);
        activity?.SetTag("http.status_code", (int)response.StatusCode);

        return response;
    }
}
