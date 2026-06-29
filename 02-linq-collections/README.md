# 02 LINQ and Collections — Level 2

## Goal

Master collection types, LINQ behavior, and performance implications.

## Topics Covered

- Array vs List<T> vs LinkedList<T>
- Dictionary<TKey,TValue> and HashSet<T>
- IEnumerable<T> vs IQueryable<T>
- Deferred execution and materialization
- LINQ operators (Select, Where, GroupBy, Join, Aggregate)
- Performance characteristics (Big O)

## Code Examples

- `CollectionsDemo.cs` — common collection operations
- `LinqExamples.cs` — deferred execution, materialization traps
- `IQueryableVsIEnumerable.cs` — why it matters for EF Core

## Interview Readiness

I should be able to explain:

- Why Dictionary lookup is O(1)
- Difference between List<T> and array
- IEnumerable<T> vs IQueryable<T> and query provider implications
- Why LINQ can hide performance issues
- When to materialize with ToList, ToArray, First, Single
