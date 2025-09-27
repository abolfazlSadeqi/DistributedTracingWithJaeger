
using JaegerDemo.Classes.Extensions;
using JaegerDemo.Classes.Integrations;
using JaegerDemo.Controllers.http;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);


//builder.Services.AddTracing();

//builder.Services.AddHttpClient<PaymentGatewayClient>()
//    .AddHttpMessageHandler<HttpClientTracingHandler>();


// Resource Metadata
var resourceBuilder = ResourceBuilder.CreateDefault()
    .AddService("JaegerDemo", "1.1.1");

// Tracing
builder.Services.AddOpenTelemetry()
    .WithTracing(tp =>
    {
        tp.SetResourceBuilder(resourceBuilder)
          .AddAspNetCoreInstrumentation()
          .AddHttpClientInstrumentation()
          .AddSource(
              "test.Api",
              "test.Services",
              "test.Repository",
              "test.Integration",
              "test.Messaging")

          .AddJaegerExporter(o =>
          {
              o.AgentHost = "localhost";
              o.AgentPort = 6831;
          });
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient(); 
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MultiStepTraceService API V1");
        c.RoutePrefix = string.Empty;
    });
}
app.UseTracing();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();
