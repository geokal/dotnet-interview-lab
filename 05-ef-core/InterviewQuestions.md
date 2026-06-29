# Interview Questions — EF Core and SQL

Answer these out loud, without notes.

## Level 1: Fundamentals

1. What is **DbContext**? What does it manage?
2. Why is **DbContext usually scoped**?
3. **Tracking vs no-tracking** — when do you use each?
4. What is **projection**? Why does it improve performance?
5. What causes **N+1 queries**? How do you prevent them?

## Level 2: Performance

6. What are **indexes**? How do they affect reads and writes?
7. How do **transactions** work in EF Core?
8. What is **optimistic concurrency**? How do you implement it?
9. When would you use **raw SQL** instead of LINQ?
10. How do you **debug a slow query**?

## Level 3: Advanced

11. What is the difference between **eager loading**, **lazy loading**, and **explicit loading**?
12. What are **split queries**? When would you use them?
13. What is **keyset pagination** vs **offset pagination**?
14. What is **connection resiliency**? How do you enable it?
15. How do you **migrate** between schema versions?

## Level 4: Traps

16. Why is returning **IQueryable from an API layer** risky?
17. What happens if you **project with Select** but include unmapped properties?
18. How does **AsNoTracking** affect memory usage for large queries?
19. What is a **table scan** and how do you avoid it?
20. How do you handle **deadlocks** in EF Core?
