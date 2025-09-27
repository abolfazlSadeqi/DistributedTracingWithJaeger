using JaegerDemo.Classes.Core;
using System.Diagnostics;

namespace JaegerDemo.Controllers.http;

public class PaymentGatewayClient
{
    private readonly HttpClient _client;

    public PaymentGatewayClient(HttpClient client) => _client = client;

    public async Task<bool> ProcessPayment(decimal amount)
    {
        using var activity = TracingHelper.StartActivity(
            ActivitySources.Integration,
            SpanNames.Integration_Payment_Process,
            new() { ["payment.amount"] = amount },
            ActivityKind.Client);

        var response = await _client.PostAsJsonAsync("/payments", new { amount });
        activity?.SetTag("http.status_code", (int)response.StatusCode);

        return response.IsSuccessStatusCode;
    }
}

