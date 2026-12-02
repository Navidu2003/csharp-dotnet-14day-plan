// ============================================================================
// 5. GENERIC REPOSITORY INTERFACE (Interfaces/IRepository.cs)
// Concepts: Generics (<TKey, TEntity>), type constraints, Task<T>, CancellationToken
// ============================================================================
namespace Day05_ModernCSharpAsync.Interfaces;

public interface IRepository<TKey, TEntity>
    where TKey : notnull
    where TEntity : class
{
    Task AddAsync(TKey key, TEntity entity, CancellationToken ct = default);
    Task<TEntity?> GetByIdAsync(TKey key, CancellationToken ct = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<bool> ExistsAsync(TKey key, CancellationToken ct = default);
    Task<bool> DeleteAsync(TKey key, CancellationToken ct = default);
}
