using System.Collections.Concurrent;
using Day06_AspNetCoreWebApi.Interfaces;

namespace Day06_AspNetCoreWebApi.Repositories;

public class InMemoryRepository<TKey, TEntity> : IRepository<TKey, TEntity>
    where TKey : notnull
    where TEntity : class
{
    private readonly ConcurrentDictionary<TKey, TEntity> _store = new();

    public Task AddAsync(TKey key, TEntity entity, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        _store[key] = entity;
        return Task.CompletedTask;
    }

    public Task<TEntity?> GetByIdAsync(TKey key, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_store.TryGetValue(key, out var entity) ? entity : null);
    }

    public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        IReadOnlyList<TEntity> result = _store.Values.ToList().AsReadOnly();
        return Task.FromResult(result);
    }

    public Task<bool> ExistsAsync(TKey key, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_store.ContainsKey(key));
    }

    public Task<bool> UpdateAsync(TKey key, TEntity entity, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (!_store.ContainsKey(key)) return Task.FromResult(false);
        _store[key] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(TKey key, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_store.TryRemove(key, out _));
    }
}
