// ============================================================================
// 6. THREAD-SAFE ASYNC REPOSITORY (Repositories/InMemoryRepository.cs)
// Concepts: ConcurrentDictionary, async/await I/O simulation, CancellationToken
// ============================================================================
using System.Collections.Concurrent;
using Day05_ModernCSharpAsync.Interfaces;

namespace Day05_ModernCSharpAsync.Repositories;

public class InMemoryRepository<TKey, TEntity> : IRepository<TKey, TEntity>
    where TKey : notnull
    where TEntity : class
{
    private readonly ConcurrentDictionary<TKey, TEntity> _store = new();

    public async Task AddAsync(TKey key, TEntity entity, CancellationToken ct = default)
    {
        await Task.Delay(50, ct);
        _store[key] = entity;
    }

    public async Task<TEntity?> GetByIdAsync(TKey key, CancellationToken ct = default)
    {
        await Task.Delay(30, ct);
        return _store.TryGetValue(key, out var entity) ? entity : null;
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        await Task.Delay(40, ct);
        return _store.Values.ToList().AsReadOnly();
    }

    public async Task<bool> ExistsAsync(TKey key, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        await Task.Yield();
        return _store.ContainsKey(key);
    }

    public async Task<bool> DeleteAsync(TKey key, CancellationToken ct = default)
    {
        await Task.Delay(30, ct);
        return _store.TryRemove(key, out _);
    }
}
