# Testing — Quick Notes

## Unit Tests vs Integration Tests

| Unit Test | Integration Test |
|-----------|-----------------|
| Tests single unit in isolation | Tests multiple components together |
| External dependencies mocked | Real dependencies (DB, API) |
| Fast | Slower |
| No network/IO | Real IO |
| High coverage | Critical paths only |

## What to Mock

- External HTTP calls
- File system operations
- Email, SMS, external services
- DbContext (use interfaces, or use real DB with Testcontainers)

## What NOT to Mock

- Value objects and DTOs
- LINQ operations
- Simple business logic (test it directly)
- EF Core queries (use real DB or SQLite in-memory)

## EF Core InMemory Limitations

- No real SQL generation
- No constraint validation
- No transaction behavior
- No concurrency conflicts
- No query plan optimization
- Does not enforce foreign keys
- **Use SQLite in-memory mode** as a closer approximation, or Testcontainers for real DB

## WebApplicationFactory

- `WebApplicationFactory<TEntryPoint>` — bootstraps the full ASP.NET Core pipeline
- Can override services with `ConfigureTestServices`
- Supports custom `WebApplicationFactoryClientOptions`
- Works with `HttpClient` for full integration tests
- `IAsyncLifetime` for setup/teardown

## Testing Minimal APIs

- Use `HttpClient` from `WebApplicationFactory`
- Send requests and assert on responses
- Test validation, error handling, and success paths
- Use `IServiceCollection` overrides for test doubles
