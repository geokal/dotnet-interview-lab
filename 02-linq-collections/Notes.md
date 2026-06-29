# Collections and LINQ — Quick Notes

## Collection Big O

| Operation | Array | List<T> | Dictionary<K,V> | HashSet<T> | LinkedList<T> |
|-----------|-------|---------|-----------------|------------|---------------|
| Index access | O(1) | O(1) | O(1) (key) | N/A | O(n) |
| Search | O(n) | O(n) | O(1) | O(1) | O(n) |
| Insert at end | N/A | O(1) amortized | O(1) | O(1) | O(1) |
| Insert at index | O(n) | O(n) | N/A | N/A | O(1) (if node known) |
| Remove | O(n) | O(n) | O(1) | O(1) | O(1) (if node known) |

## IEnumerable<T> vs IQueryable<T>

| IEnumerable<T> | IQueryable<T> |
|----------------|---------------|
| In-memory | External data source (SQL, etc.) |
| LINQ to Objects | LINQ to SQL / Provider |
| Func<T,bool> delegates | Expression trees |
| Filters client-side | Filters server-side |
| Use for in-memory collections | Use for EF Core queries |

## Deferred Execution

- LINQ queries do NOT execute when defined — only when enumerated
- Operators that defer: Select, Where, GroupBy, OrderBy
- Operators that force execution: ToList, ToArray, First, Single, Count, Any
- Multiple enumerations re-execute the query

## Materialization Traps

- **ToList too early**: loads all data into memory, prevents server-side filtering
- **No ToList at all**: query executes multiple times (N+1), or connection closed before enumeration
- **Single vs First**: Single throws if more than one result; First doesn't
- **Count() vs Any()**: Count enumerates all items; Any stops at first match

## Key LINQ Operators

- `Where` — filtering
- `Select` — projection
- `SelectMany` — flattening nested collections
- `GroupBy` — grouping
- `OrderBy` / `ThenBy` — sorting
- `Join` — inner join
- `GroupJoin` — left join
- `Distinct` — unique items
- `Aggregate` — custom accumulation
- `Union`, `Intersect`, `Except` — set operations
