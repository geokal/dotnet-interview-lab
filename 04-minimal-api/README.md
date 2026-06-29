# 04 ASP.NET Core and Minimal APIs — Level 4

## Goal

Build an interview-quality API with modern ASP.NET Core patterns.

## Topics Covered

- Minimal APIs vs Controllers
- Request pipeline and middleware
- Dependency Injection lifetimes
- Configuration and Options pattern
- Logging (ILogger)
- ProblemDetails error responses
- Request validation
- Routing and filters
- Health checks

## Code Examples

- `ProductsApi/Program.cs` — Minimal API endpoints
- `ProductsApi/Product.cs` — domain model
- `ProductsApi/ProductService.cs` — business logic with DI
- `ProductsApi/ProductValidator.cs` — request validation
- `ProductsApi/GlobalExceptionHandler.cs` — error handling

## Interview Readiness

I should be able to explain:

- Middleware order and why it matters
- Singleton vs Scoped vs Transient
- Why DbContext is usually scoped
- Minimal APIs vs Controllers tradeoffs
- How configuration is loaded and overridden
