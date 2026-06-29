# Architecture and System Design — Quick Notes

## Architecture Styles

| Style | Description | When to use |
|-------|-------------|-------------|
| Layered | Presentation → Business → Data | Simple CRUD apps |
| Clean Architecture | Dependency inversion, core at center | Complex business logic |
| Vertical Slices | Feature-based organization | Evolving domains, CQRS |
| CQRS | Separate read/write models | Different read/write shapes |

## DTOs, Domain Models, Persistence Models

- **DTO**: data transfer, shaped for API consumer
- **Domain model**: business logic and rules
- **Persistence model**: database mapping (EF Core entity)
- Keep them separate — don't expose EF entities to the API layer
- Use AutoMapper or manual mapping between layers

## Repository Pattern

- Provides abstraction over data access
- Useful for: unit testing (mockable), centralized query logic
- Unnecessary when: using EF Core directly (DbContext is already a repository + UoW)
- Modern view: IQueryable leaks — concrete repositories are safer

## API Design

- Consistent naming: nouns, plural (`/api/products`)
- HTTP verbs: GET (read), POST (create), PUT (replace), PATCH (update), DELETE
- Status codes: 200 OK, 201 Created, 204 No Content, 400 Bad Request, 404 Not Found, 409 Conflict, 500 Server Error
- Versioning: URL path `/api/v1/products` or header
- Pagination: offset/limit or cursor-based
- Error responses: ProblemDetails (RFC 7807)

## Observability

| Pillar | Tool | Purpose |
|--------|------|---------|
| Logging | Serilog, ILogger | Events and errors |
| Metrics | Prometheus, App Metrics | Counters, histograms |
| Tracing | OpenTelemetry, Jaeger | Request flow across services |

## Scaling

- **Reads**: caching, read replicas, CDN
- **Writes**: queue writes, batch processing, CQRS
- **Database**: indexes, partitioning, sharding
- **Application**: horizontal scaling (stateless), vertical scaling (more resources)

## Resilience

- Retries with exponential backoff
- Circuit breaker pattern
- Timeout policies
- Bulkhead isolation
- Polly library for all of the above
- Graceful degradation
- Health checks for readiness/liveness
