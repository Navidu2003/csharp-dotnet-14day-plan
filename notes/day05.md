# Day 05 Study Notes: Modern & Intermediate C#

## 1. Generics & Type Constraints (`IRepository<TKey, TEntity>`)
- Created a reusable generic repository (`InMemoryRepository<TKey, TEntity>`) constrained with `where TKey : notnull` and `where TEntity : class`.
- Eliminates repetitive CRUD boilerplate across entities while maintaining full compile-time type safety.

## 2. Records & Immutability (`StudentDto`, `OperationResult<T>`)
- Used C# positional `record` types for read-only DTOs (`StudentDto`) and generic operation wrappers (`OperationResult<T>`).
- Records provide built-in value-based equality, clean `ToString()` formatting, and non-destructive mutation via `with` expressions.

## 3. Nullable Reference Types (`#nullable enable`)
- Made optional fields explicit (`string? Email`) and used safe null handling (`student.Email ?? "N/A"`, `student is null`) to eliminate `NullReferenceException` warnings at compile time.

## 4. Asynchronous Programming (`async` / `await`, `Task<T>`, `Task.WhenAll`)
- Converted repository and service operations to non-blocking `async` methods returning `Task` / `Task<T>` with `CancellationToken` support.
- Used `Task.WhenAll` in `GenerateParallelCourseAnalyticsAsync` to compute per-course summaries concurrently.
