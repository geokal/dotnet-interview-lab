# Async and Await — Quick Notes

## async/await Mechanics

- `async` keyword enables `await` in a method
- Compiler generates a state machine (not a new thread)
- `await` yields control to caller until the awaited task completes
- Synchronization context captured by default (ConfigureAwait(true))
- `ConfigureAwait(false)` skips context capture — use in library code

## Thread Pool

- Thread pool manages worker threads
- `Task.Run` queues work to the thread pool
- async/await does NOT create threads — it uses the current thread while active
- IO-bound work: no thread blocked during wait (completion ports)
- CPU-bound work: use Task.Run or Parallel.ForEach

## CancellationToken

- Cooperative cancellation — token must be observed
- `ThrowIfCancellationRequested()` throws OperationCanceledException
- `IsCancellationRequested` for graceful exit
- `CancellationTokenSource` creates tokens and signals cancellation
- Always pass cancellation tokens through the call stack

## Exception Handling

- Exceptions in async methods are captured in the Task
- `await` re-throws the captured exception
- Multiple exceptions: Task.WhenAll wraps in AggregateException
- Unobserved Task exceptions: TaskScheduler.UnobservedTaskException event
- `async void` exceptions crash the process — never use (except event handlers)

## Traps

| Pattern | Problem |
|---------|---------|
| `.Result` / `.Wait()` | Deadlock in UI/ASP.NET contexts |
| `async void` | Exceptions crash process, not awaitable |
| Fire-and-forget Task | Unobserved exceptions, no error handling |
| Blocking in async path | Thread pool starvation |

## Channel<T>

- Thread-safe producer/consumer queue
- `Channel.CreateBounded<T>` / `Channel.CreateUnbounded<T>`
- `Writer.WriteAsync` / `Reader.ReadAsync`
- Backpressure via bounded channels
- Async-compatible (no blocking)

## Concurrency Primitives

| Primitive | Purpose |
|-----------|---------|
| `lock` | Mutual exclusion, thread-based |
| `SemaphoreSlim` | Async-compatible semaphore |
| `ReaderWriterLockSlim` | Read/write separation |
| `Channel<T>` | Producer-consumer queue |
| `ConcurrentDictionary<K,V>` | Thread-safe dictionary |
