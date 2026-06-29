# Caching — Quick Notes

## Cache Types

| Type | Scope | Storage | Use Case |
|------|-------|---------|----------|
| IMemoryCache | Per instance | RAM | Single server, local data |
| IDistributedCache | Shared across instances | Redis, SQL Server | Multi-server, shared state |

## Memory Cache (IMemoryCache)

- `IMemoryCache` — injected via DI (singleton)
- `cache.GetOrCreate(key, factory)` — atomic get-or-set
- Sliding expiration: reset TTL on access
- Absolute expiration: fixed expiration time
- Size limits: `MemoryCacheEntryOptions.Size` + `SizeLimit`

## Distributed Cache (IDistributedCache)

- `IDistributedCache` — injected via DI (singleton)
- `Set`, `Get`, `Remove` — byte[] based
- `Microsoft.Extensions.Caching.StackExchangeRedis` — Redis provider
- `Microsoft.Extensions.Caching.SqlServer` — SQL Server provider
- Higher latency than memory cache

## Cache Invalidation

- **TTL (Time To Live)**: simplest — evict after fixed time
- **Sliding expiration**: evict if not accessed recently
- **Event-driven**: invalidate on data change (publish/invalidate pattern)
- **Write-through**: update cache on write
- **Cache-aside**: app checks cache → checks DB → populates cache

## Cache Stampede

- Multiple requests simultaneously miss cache and all hit DB
- Prevention: `GetOrCreate` is atomic, `SemaphoreSlim` to gate requests
- Early expiration: refresh cache before TTL expires

## When to Cache

- Read-heavy endpoints (GET Product, GET Catalog)
- Expensive computations (reports, aggregations)
- Data that changes infrequently (reference data, configuration)
- Session data (in distributed cache)

## When NOT to Cache

- Write-heavy operations
- Highly volatile data (real-time prices)
- Per-user private data without isolation
- Data requiring strong consistency
