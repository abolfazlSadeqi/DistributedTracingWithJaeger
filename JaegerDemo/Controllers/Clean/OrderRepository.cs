using JaegerDemo.Classes.Core;

namespace JaegerDemo.Controllers.Clean;

public class OrderRepository
{
    public async Task SaveAsync(OrderDto dto)
    {
        using var activity = TracingHelper.StartActivity(
            ActivitySources.Repository,
            SpanNames.Repository_Order_Save,
            new() { ["db.operation"] = "insert", ["db.table"] = "Orders" });

        // EF Core / Dapper call
        await Task.Delay(10);
    }
}

