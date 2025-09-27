using JaegerDemo.Classes.Core;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JaegerDemo.Controllers.Clean;

[ApiController]
[Route("api/[controller]")]
public class OrderCleanController : Controller
{
   
    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder(OrderDto dto)
    {
        OrderService _orderService=new OrderService();
        // ورودی → Server span
        using var activity = TracingHelper.StartActivity(
            ActivitySources.Api,
            SpanNames.Api_CreateOrder,
            new() { ["http.route"] = "POST /orders" },
            ActivityKind.Server);




        await _orderService.CreateAsync(dto);
        return Ok();
    }

}

