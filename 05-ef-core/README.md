# 05 EF Core and SQL — Level 5

## Goal

Handle data access questions with confidence — queries, performance, and design.

## Topics Covered

- DbContext lifecycle and registration
- Tracking vs no-tracking queries
- Projections and DTOs
- Pagination
- Include and ThenInclude
- N+1 query problem
- Split queries
- Transactions
- Migrations
- Indexes
- Query plans
- Optimistic concurrency
- Connection resiliency
- Raw SQL and bulk operations

## Code Examples

- `OrdersApi/AppDbContext.cs` — DbContext setup
- `OrdersApi/Order.cs` and `Customer.cs` — entities
- `OrdersApi/OrderEndpoints.cs` — EF Core query patterns
- `OrdersApi/Queries.md` — query reference

## Interview Readiness

I should be able to explain:

- What causes N+1 queries and how to detect them
- Why projection matters for performance
- When tracking is useful
- How indexes affect reads vs writes
- Optimistic vs pessimistic concurrency
- Why returning IQueryable from API layers is risky
