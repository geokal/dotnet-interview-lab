# 08 Background Services — Level 8

## Goal

Handle background work, queuing, and retry patterns in .NET.

## Topics Covered

- BackgroundService and IHostedService
- Channel<T> for in-memory queues
- Retry patterns (polynomial backoff, exponential backoff)
- Idempotency
- Outbox pattern concept
- Fire-and-forget dangers

## Code Examples

- `BackgroundQueue.cs` — Channel-based queue processor
- `Worker.cs` — BackgroundService implementation
- `IdempotencyNotes.md` — idempotency patterns

## Interview Readiness

I should be able to explain:

- Why background work should not be fire-and-forget tasks
- When to use Channel<T> vs a message broker
- What idempotency means and why it matters
- How retries can create duplicate operations
- When to use the outbox pattern
