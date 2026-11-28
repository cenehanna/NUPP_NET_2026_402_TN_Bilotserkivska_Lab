using System.Collections;
using System.Linq.Expressions;
using Zoo.Common.Models;

namespace Zoo.Common.Interfaces;

public interface ICrudServiceAsync<T> : IEnumerable<T>
    where T : class, IEntity
{
    Task<bool> CreateAsync(T element);

    /// <summary>
    /// Reads a single entity by ID without loading related entities.
    /// </summary>
    Task<T?> ReadAsync(Guid id);

    /// <summary>
    /// Reads a single entity by ID with related entities included.
    /// </summary>
    Task<T?> ReadAsync(Guid id, params Expression<Func<T, object>>[] includes);

    Task<IEnumerable<T>> ReadAllAsync();
    Task<IEnumerable<T>> ReadAllAsync(params Expression<Func<T, object>>[] includes);

    /// <summary>
    /// Reads a page of entities with pagination and optional related entities.
    /// Performs ordering and pagination at database level for better performance.
    /// </summary>
    Task<IEnumerable<T>> ReadAllAsync(int page, int amount, params Expression<Func<T, object>>[] includes);

    Task<bool> UpdateAsync(T element);
    Task<bool> RemoveAsync(T element);
    Task<bool> SaveAsync();

    event ZooNotificationHandler? OperationPerformed;
}