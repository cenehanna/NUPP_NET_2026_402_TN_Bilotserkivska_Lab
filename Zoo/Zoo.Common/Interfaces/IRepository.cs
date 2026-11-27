using System.Linq.Expressions;

namespace Zoo.Common.Interfaces;

public interface IRepository<T> where T : class, IEntity
{
    /// <summary>
    /// Gets a single entity by ID without loading related entities.
    /// </summary>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets a single entity by ID with related entities included.
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes);

    /// <summary>
    /// Gets all entities without loading related entities.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Gets all entities with related entities included.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);

    /// <summary>
    /// Gets a page of entities ordered by ID with optional related entities included.
    /// </summary>
    Task<IEnumerable<T>> GetPageAsync(int page, int amount, params Expression<Func<T, object>>[] includes);

    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task SaveAsync();
}