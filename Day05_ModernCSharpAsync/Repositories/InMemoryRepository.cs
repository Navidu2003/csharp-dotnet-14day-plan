using Day05_ModernCSharpAsync.Interfaces;

namespace Day05_ModernCSharpAsync.Repositories;

public class InMemoryRepository<TKey, TEntity> : IRepository<TKey, TEntity>
    where TKey : notnull
    where TEntity : class
{
    private readonly Dictionary<TKey, TEntity> _store = new();

    public async Task AddAsync(TKey key, TEntity entity, CancellationToken ct = default)
    {
        await Task.Delay(50, ct); // Simulates async DB I/O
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
        await Task.Yield();
        return _store.ContainsKey(key);
    }

    public async Task<bool> DeleteAsync(TKey key, CancellationToken ct = default)
    {
        await Task.Delay(30, ct);
        return _store.Remove(key);
    }
}
