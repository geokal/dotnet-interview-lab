# ASP.NET Core — Quick Notes

## Middleware

- Request pipeline components registered with `app.Use*`
- Order matters: each middleware can pass to the next (or short-circuit)
- Common order: Exception → HSTS → HTTPS → Static Files → Routing → Auth → CORS → Endpoints
- Custom middleware: class with `InvokeAsync(HttpContext, RequestDelegate)`

## DI Lifetimes

| Lifetime | Instance created | Use case |
|----------|-----------------|----------|
| Singleton | Once per app | Configuration, caches, stateless services |
| Scoped | Once per request | DbContext, unit of work |
| Transient | Every injection | Lightweight, stateless services |

- Captive dependency trap: singleton depending on scoped
- DbContext is scoped because it tracks entities per request

## Options Pattern

- `IOptions<T>` — singleton, reads on first access
- `IOptionsSnapshot<T>` — scoped, reads per request (reloads on change)
- `IOptionsMonitor<T>` — singleton, read and change notifications
- Example: `services.Configure<MyOptions>(configuration.GetSection("MyOptions"))`

## Minimal APIs vs Controllers

| Minimal API | Controller |
|-------------|------------|
| Less boilerplate | More structure |
| Top-level functions | Class-based |
| Manual DI via args | Automatic DI via constructor |
| `Results.Ok`, `Results.BadRequest` | `ControllerBase` methods |
| Good for simple APIs | Good for complex APIs |

## Error Handling

- `app.UseExceptionHandler()` — global error handler
- `app.UseStatusCodePages()` — friendly status pages
- `ProblemDetails` — RFC 7807 standard error response
- `IExceptionHandler` — custom exception handler (C# 10+)
- Never expose stack traces to clients

## Validation

- `IValidatableObject` on models
- FluentValidation library (popular)
- `System.ComponentModel.DataAnnotations` annotations
- Minimal API filters for validation
- Return `TypedResults.ValidationProblem` with errors

## Logging

- `ILogger<T>` injected via DI
- Structured logging (`Log.Information("Order {Id} created", order.Id)`)
- Log levels: Trace → Debug → Information → Warning → Error → Critical
- Serilog, NLog, or built-in Microsoft.Extensions.Logging
- Avoid string interpolation in logging — use structured placeholders
