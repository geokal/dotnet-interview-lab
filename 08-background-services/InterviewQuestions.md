# Interview Questions — Background Services

Answer these out loud, without notes.

## Level 1: Fundamentals

1. How do you handle **background jobs** in ASP.NET Core?
2. How do you **design for retries**?
3. What is **idempotency**? Why does it matter for background work?
4. When would you use **Channel\<T\>** instead of a message broker?
5. Why should you avoid **fire-and-forget tasks** in ASP.NET Core?

## Level 2: Patterns

6. What is the **outbox pattern**? What problem does it solve?
7. What is the difference between **BackgroundService** and **IHostedService**?
8. How do you implement **graceful shutdown** for a background service?
9. How do you handle **errors** in a background service?
10. What is **backpressure**? How do you implement it with Channel\<T\>?

## Level 3: Production

11. How do you **scale background workers**?
12. What is the **compensating transaction pattern**?
13. How do you **monitor** background job health?
14. What is the difference between **at-least-once** and **exactly-once** delivery?
15. How do you handle **poison messages** (messages that repeatedly fail)?
