# C# Core — Quick Notes

## Class vs Struct vs Record

| Aspect | Class | Struct | Record |
|--------|-------|--------|--------|
| Type | Reference type | Value type | Reference type (class) or value type (struct) |
| Inheritance | Supported | No | Supported (record class) |
| Equality | Reference equality | Value equality (default) | Value equality (compiler-generated) |
| Mutability | Mutable | Mutable | Immutable by default (init) |
| Nullable | Yes | No (unless Nullable<T>) | Yes |
| Use case | Complex behavior | Small data, short-lived | Immutable data, DTOs |

## Interface vs Abstract Class

| Interface | Abstract Class |
|-----------|---------------|
| No state/fields | Can have state |
| Multiple inheritance | Single inheritance only |
| Default methods (C# 8+) | Can have implemented methods |
| Contract only | Partial implementation |
| Prefer for polymorphism | Prefer for shared base logic |

## Generics

- Type parameters: `List<T>`, `Dictionary<TKey, TValue>`
- Constraints: `where T : class`, `where T : struct`, `where T : new()`, `where T : IComparable`
- Avoid boxing for value types
- Type erasure at runtime (reification in .NET)

## Boxing and Unboxing

- Boxing: value type → object (heap allocation)
- Unboxing: object → value type (type check required)
- Avoid in hot paths (measure with BenchmarkDotNet)

## Nullable Reference Types (NRT)

- Enabled with `#nullable enable` or in `.csproj`
- `string?` vs `string` — compiler tracks null state
- `[NotNull]`, `[MaybeNull]`, `[AllowNull]` attributes
- Does NOT affect runtime — compile-time only

## Pattern Matching

- `is` pattern: `x is int value`
- `switch` expression: `value switch { 1 => "one", _ => "other" }`
- Property pattern: `{ Name: "test" }`
- Tuple pattern: `(1, 2) => "one-two"`
- List pattern (C# 11): `[1, 2, ..]`

## Exception Handling

- `try` / `catch` / `finally`
- Catch specific types first, general last
- `ExceptionDispatchInfo` for rethrowing with original stack trace
- Avoid exceptions for control flow
- Use `ArgumentNullException.ThrowIfNull` (C# 10+)

## IDisposable

- Release unmanaged resources
- `using` statement ensures Dispose called
- `await using` for IAsyncDisposable
- `try/finally` equivalent under the hood
- Never call Dispose twice without protection
