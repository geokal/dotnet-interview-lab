# Interview Questions — ASP.NET Core

Answer these out loud, without notes.

## Level 1: Fundamentals

1. What is **middleware**? How does the pipeline work?
2. Why does **middleware order** matter? Show the typical order.
3. What are **DI lifetimes** (Singleton, Scoped, Transient)?
4. What is the **options pattern**? How is it configured?
5. **Minimal APIs vs Controllers** — what are the tradeoffs?
6. How do you **handle errors** in ASP.NET Core?
7. What is **ProblemDetails** (RFC 7807)?
8. How do you **validate requests** in Minimal APIs?
9. How do you **log useful information**?

## Level 2: Design

10. What is the **captive dependency trap**? How do you avoid it?
11. How does **configuration** work? What sources does it load from?
12. How does **IOptionsSnapshot** differ from IOptions?
13. How do you add a **health check** endpoint?
14. What are **filters** in Minimal APIs? Show an example.
15. How do you structure a **larger Minimal API** project?

## Level 3: Production

16. How do you handle **cors** in ASP.NET Core?
17. How do you use **rate limiting**?
18. How do you configure **HTTPS redirection**?
19. What is the **hosting model**? WebApplication vs WebHost?
20. How do you **customize the request pipeline** per environment?
