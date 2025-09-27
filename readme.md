
# Distributed Tracing with OpenTelemetry & Jaeger in .NET

This repository demonstrates **distributed tracing** in .NET applications using **OpenTelemetry** and **Jaeger**.  
It includes two approaches to implement tracing in your controllers and services:

- **Simple Approach** – quick and minimal setup  
  Code located in: `Controllers/Simple`

- **Clean/Structured Approach** – uses a custom infrastructure for better maintainability and scalability  
  Code located in: `Controllers/Clean`

---

# Step-by-Step Guide to Setting Up Distributed Tracing in .NET with OpenTelemetry & Jaeger

## Step 1: Install Jaeger

### Option 1: Docker (Recommended)
```bash
docker run -d --name jaeger \
  -e COLLECTOR_ZIPKIN_HTTP_PORT=9411 \
  -p 5775:5775/udp -p 6831:6831/udp -p 6832:6832/udp \
  -p 5778:5778 -p 16686:16686 -p 14268:14268 \
  -p 14250:14250 -p 9411:9411 \
  jaegertracing/all-in-one:latest
````

* Access UI: [http://localhost:16686](http://localhost:16686)
* Key ports: `16686` (UI), `14268` (HTTP traces)

### Option 2: Windows Binary

1. Download Jaeger from [Jaeger Downloads](https://www.jaegertracing.io/download/)
2. Extract to `C:\jaeger`
3. Run:

```cmd
cd C:\jaeger
jaeger-all-in-one.exe
```

4. Open UI: [http://localhost:16686](http://localhost:16686)

---

## Step 2: Install Required NuGet Packages

| Package                                    | Purpose                               |
| ------------------------------------------ | ------------------------------------- |
| `OpenTelemetry`                            | Core SDK for spans and TracerProvider |
| `OpenTelemetry.Extensions.Hosting`         | Integration with ASP.NET Core         |
| `OpenTelemetry.Instrumentation.AspNetCore` | Incoming HTTP requests                |
| `OpenTelemetry.Instrumentation.Http`       | Outgoing HTTP requests                |
| `OpenTelemetry.Exporter.Jaeger`            | Send traces to Jaeger                 |

---

## Step 3: Setup OpenTelemetry in Program.cs

```csharp
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var resourceBuilder = ResourceBuilder.CreateDefault()
    .AddService("MyService", serviceVersion: "1.0.0")
    .AddEnvironmentVariableDetector()
    .AddProcessDetector()
    .AddRuntimeDetector();

builder.Services.AddOpenTelemetry()
    .WithTracing(tp =>
    {
        tp.SetResourceBuilder(resourceBuilder)
          .AddAspNetCoreInstrumentation()
          .AddHttpClientInstrumentation()
          .AddJaegerExporter(o =>
          {
              o.AgentHost = "localhost";
              o.AgentPort = 6831;
          });
    });
```

---

## Step 4: Using Tracing in Controllers & Services

### 1. Create a Custom Span

```csharp
private static readonly ActivitySource ActivitySource = new("MyService");

public void DoWork()
{
    using var activity = ActivitySource.StartActivity("DoWork", ActivityKind.Internal);
    Thread.Sleep(200);
    activity?.SetStatus(ActivityStatusCode.Ok);
}
```

### 2. Add Attributes & Events

```csharp
activity?.SetTag("order.id", "12345");
activity?.AddEvent(new ActivityEvent("Validation started"));
activity?.AddEvent(new ActivityEvent("Validation completed"));
```

### 3. Record Exceptions

```csharp
catch (Exception ex)
{
    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
    activity?.AddEvent(new ActivityEvent("Exception", new ActivityTagsCollection
    {
        { "exception.type", ex.GetType().ToString() },
        { "exception.message", ex.Message }
    }));
}
```

### 4. Context Propagation

```csharp
var client = _httpClientFactory.CreateClient();
var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");

Propagators.DefaultTextMapPropagator.Inject(
    new PropagationContext(activity?.Context ?? default, Baggage.Current),
    request, (req, key, value) => req.Headers.Add(key, value));

var response = await client.SendAsync(request);
```

---

## Step 5: Viewing Traces

* Open **Jaeger UI**: [http://localhost:16686](http://localhost:16686)
* Explore traces, spans, parent-child hierarchies, events, and attributes

---

## What is Distributed Tracing

Distributed Tracing tracks requests across multiple services, databases, and external calls in distributed systems.
It reveals full request paths, execution times, and dependencies, helping identify bottlenecks, diagnose errors, and improve performance—beyond what logs or metrics alone can show.

---

## Ecosystem & Tools

* **OpenTelemetry** – Open-source standard/framework supporting many languages and services; generates automatic/custom spans and exports data to backends (Jaeger, Zipkin, OTLP, Console).
* **Jaeger** – Popular backend for visualizing traces; shows spans, timings, attributes, and errors; works for dev and production.
* **Zipkin** – Lightweight alternative, better for small teams and test environments.
* **OpenTelemetry Collector** – Central hub for collecting, batching, filtering, and exporting traces to multiple backends.
* **Console/Debug Exporter** – Prints spans for debugging before sending to backends.

---

## Core Concepts

* **Trace**: Complete journey of a request; made of spans, identified by `TraceId`.
* **Span**: Basic unit representing an operation (HTTP call, SQL query, gRPC, computation). Includes `SpanId`, parent ID, attributes, events, status, and timing.
* **Attributes / Tags**: Metadata like HTTP method, URL, status code, DB queries.
* **Events**: Time-specific logs inside a span (e.g., cache miss, retry, validation error).
* **Context Propagation**: Transfers trace info across services (e.g., via `traceparent` headers).
* **Baggage**: Shared metadata across the entire trace (e.g., UserId, TenantId).
* **Sampler**: Controls which requests are traced (all, none, ratio-based, or parent-based).
* **Exporter**: Sends trace data to visualization tools (Console, Jaeger, Zipkin, OTLP).
* **Resource**: Identifies the service/environment (name, version, environment, host).
* **Parent/Child Hierarchy**: Spans form tree-like structures to represent nested operations.
* **Status**: Each span may be `Unset`, `Ok`, or `Error`.
* **Links**: Connect spans with multiple parents (useful in async or fan-in/out scenarios).
* **End-to-End Trace**: Combines all the above to give a full map of request flow, timings, dependencies, and errors across the system.

---

## Packages Overview

### Core Packages

* **OpenTelemetry** – Core SDK. Builds `TracerProvider`, manages spans.
  Example:

  ```csharp
  using (var span = tracer.StartActiveSpan("SampleOperation")) { ... }
  ```
* **OpenTelemetry.Extensions.Hosting** – Integration with ASP.NET Core/Generic Host (`IServiceCollection`).
  Example:

  ```csharp
  builder.Services.AddOpenTelemetry()
         .WithTracing(tp => tp.AddAspNetCoreInstrumentation());
  ```
* **OpenTelemetry.Api** – Interfaces and base classes (`Tracer`, `Span`). Provides access to tracing APIs.

### Instrumentation (Automatic Tracing)

* **AspNetCore** – Incoming HTTP requests
* **Http** – Outgoing HTTP calls via `HttpClient`
* **SqlClient** – SQL queries
* **StackExchangeRedis** – Redis operations
* **MongoDB** – MongoDB queries
* **GrpcNetClient** – Outgoing gRPC calls
* **Runtime** – Runtime metrics (GC, memory, thread count)

### Exporters

* **Jaeger** – Sends spans to Jaeger backend (UDP/HTTP)
* **Zipkin** – Sends spans to Zipkin backend
* **Console** – Prints spans to console for debugging
* **OTLP** – Sends spans to OTLP Collector


