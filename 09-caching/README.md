# 09 Caching — Level 8

## Goal

Understand caching strategies for production APIs.

## Topics Covered

- IMemoryCache
- IDistributedCache (Redis)
- Cache invalidation strategies
- Cache-aside pattern
- Cache stampede prevention
- When to cache (and when not to)

## Code Examples

- `CachingNotes.md` — cache patterns and tradeoffs
- Sample cache-aside implementation

## Interview Readiness

I should be able to explain:

- Difference between memory and distributed cache
- Cache invalidation strategies (TTL, sliding, event-driven)
- When to use each cache type
- How to prevent cache stampede
- Why caching adds complexity
