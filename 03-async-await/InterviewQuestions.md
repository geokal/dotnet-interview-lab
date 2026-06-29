# Interview Questions — Async and Concurrency

Answer these out loud, without notes.

## Level 1: Fundamentals

1. What does **async/await** do at the compiler level?
2. Does **async create a new thread**? Explain.
3. What is **Task**? How is it different from a thread?
4. What is a **CancellationToken**? How does it work?
5. What happens when an **async method throws** an exception?
6. What does **Task.WhenAll** do? What happens if one task fails?
7. Why should you **avoid async void**?
8. Why should you **avoid .Result and .Wait()**?

## Level 2: Patterns

9. What does **ConfigureAwait(false)** do? When would you use it?
10. What is a **ValueTask**? When is it better than Task?
11. How do you handle **multiple exceptions** from multiple tasks?
12. What is the difference between **Task.WhenAll** and **Task.WhenAny**?
13. What is a **CancellationTokenSource**? How is it used?
14. How do you implement a **timeout** with CancellationToken?

## Level 3: Concurrency

15. What is a **fire-and-forget** task? Why is it dangerous?
16. How do you safely run **background tasks** in ASP.NET Core?
17. What is **Channel\<T\>**? When would you use it?
18. What is **SemaphoreSlim**? Show an async usage example.
19. What is a **lock** statement? Why can't it be used with await?
20. What is **thread pool starvation**? How does async help?
