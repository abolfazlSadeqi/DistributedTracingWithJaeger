using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JaegerDemo.Controllers.Simple;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly ActivitySource _activitySource;

    public OrderController(ActivitySource activitySource)
    {
        _activitySource = activitySource;
    }

    [HttpPost]
    public IActionResult CreateOrder([FromBody] OrderRequest request)
    {
        using var main = _activitySource.StartActivity("CreateOrder", ActivityKind.Server);

        main?.SetTag("order.customerId", request.CustomerId);
        main?.SetTag("order.items.count", request.Items.Count);

       
        using (var validation = _activitySource.StartActivity("ValidateOrder", ActivityKind.Internal))
        {
            Thread.Sleep(200);
            validation?.SetTag("validation.status", "ok");
        }

    
        using (var db = _activitySource.StartActivity("SaveOrderToDb", ActivityKind.Internal))
        {
            Thread.Sleep(300);
            db?.SetTag("db.operation", "insert");
            db?.SetTag("db.table", "Orders");
        }

      
        using (var payment = _activitySource.StartActivity("ProcessPayment", ActivityKind.Internal))
        {
            Thread.Sleep(400);
            payment?.SetTag("payment.method", request.PaymentMethod);
            payment?.SetTag("payment.amount", request.TotalAmount);
        }

        main?.AddEvent(new ActivityEvent("Order completed successfully"));

        return Ok(new { message = "Order placed successfully" });
    }
}
