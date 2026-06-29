# Background Services — Quick Notes

## BackgroundService

- Inherit from `BackgroundService` and override `ExecuteAsync(CancellationToken)`
- Runs in a background task, managed by the ASP.NET Core host
- `StopAsync` triggers the cancellation token for graceful shutdown
- Long-running `ExecuteAsync` is the standard pattern

## Channel<T> for Queuing

- `Channel.CreateBounded<T>` — limit capacity for backpressure
- `Channel.CreateUnbounded<T>` — no limit (use carefully)
- Producer: `channel.Writer.WriteAsync(item)`
- Consumer: `await channel.Reader.ReadAsync()` or `ReadAllAsync()`
- Graceful shutdown: `channel.Writer.Complete()` finishes the reader

## Retry Patterns

- **Exponential backoff**: wait doubles after each attempt (1s, 2s, 4s, 8s...)
- **Jitter**: add randomness to prevent thundering herd
- **Circuit breaker**: stop retrying after threshold, retry later
- Polly library: `RetryPolicy`, `CircuitBreakerPolicy`, `WaitAndRetry`
- Idempotency key ensures retries don't create duplicates

## Idempotency

- Same operation applied multiple times produces the same result
- Example: payment processing should detect duplicate `paymentId`
- Use idempotency keys (client-provided unique ID) with deduplication storage
- Important for retries — without it, retries create duplicate side effects

## Fire-and-Forget Dangers

- Task exceptions become unobserved
- Unobserved exceptions trigger `TaskScheduler.UnobservedTaskException`
- Exceptions can crash the process (depends on runtime version)
- No error handling or logging
- If you must fire-and-forget, wrap in try/catch with logging

## Outbox Pattern

- Store messages in an "outbox" database table within the same transaction
- Background process reads outbox and sends messages
- Ensures at-least-once delivery
- Common with messaging systems (RabbitMQ, Azure Service Bus)
