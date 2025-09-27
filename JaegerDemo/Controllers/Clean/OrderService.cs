using JaegerDemo.Classes.Core;

namespace JaegerDemo.Controllers.Clean;

public class OrderService
{
    public async Task CreateAsync(OrderDto dto)
    {
        OrderRepository _repository = new OrderRepository();
        using var activity = TracingHelper.StartActivity(
            ActivitySources.Services,
            SpanNames.Service_Order_Create,
            new() { ["order.amount"] = dto.Amount });


        try
        {
          //  await ValidateAsync(dto);
            await _repository.SaveAsync(dto);
        }
        catch (Exception ex)
        {
            TracingHelper.RecordException(activity, ex);
            throw;
        }
    }
}

