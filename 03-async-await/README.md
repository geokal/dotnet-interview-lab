# 03 Async, Await, and Concurrency — Level 3

## Goal

Understand async/await deeply — one of the most common senior .NET topics.

## Topics Covered

- Task and ValueTask
- async/await mechanics
- ConfigureAwait
- CancellationToken
- Exception handling in async code
- Task.WhenAll and Task.WhenAny
- Fire-and-forget dangers
- Thread pool basics
- lock, SemaphoreSlim, Channel<T>

## Code Examples

- `AsyncExamples.cs` — async/await patterns
- `CancellationExample.cs` — cooperative cancellation
- `TaskWhenAllExample.cs` — concurrent operations
- `ChannelQueueExample.cs` — producer-consumer

## Interview Readiness

I should be able to explain:

- Why async does not mean parallel by default
- How cancellation flows through a call stack
- Why .Result and .Wait() can cause deadlocks
- How async exceptions behave differently
- When to use Channel<T> vs SemaphoreSlim
