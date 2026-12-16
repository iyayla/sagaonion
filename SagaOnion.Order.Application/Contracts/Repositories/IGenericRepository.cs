using SagaOnion.Order.Domain.Entities;
using System.Linq.Expressions;

namespace SagaOnion.Order.Application.Contracts.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<List<T>> FindAll(Expression<Func<T, bool>> predicate);

    IQueryable<T> FindAllAsQueryable(Expression<Func<T, bool>> predicate);

    Task<List<T>> FindAllAsync();

    Task<T[]> FindAllAsync(Expression<Func<T, bool>> predicate);

    Task<T?> FindAsync(Expression<Func<T, bool>> predicate);

    Task<T?> FindAsync(Guid id);

    Task<T?> FindAsyncWithInclude(Guid id, params Expression<Func<T, object>>[] includes);

    Task<T?> FindAsyncWithInclude(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

    Task<T?> FindDateOrderedAsync(Expression<Func<T, bool>> predicate, bool isDesc);

    Task<Guid?> FindIdentity(Expression<Func<T, bool>> predicate);

    Task<Guid[]> FindIdentities(Expression<Func<T, bool>> predicate);

    IQueryable<T> FindAllWithInclude(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

    Task<List<T>> FindAllWithIncludeList(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

    IQueryable<T> FindAllOrderedWithInclude(bool isDesc, int takeCount, Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

    Task<int> CountAsync(Expression<Func<T, bool>> predicate);

    Task<Guid> UpsertAsync(T entity, Guid? id = null);

    Task<bool> UpsertListAsync(List<T> entities, Guid?[]? ids = null);

    Task<bool> UpdateSingleProperty(Expression<Func<T, bool>> predicate, string propertyName, object propertyValue);

    Task<bool> DeleteAsync(Guid id);

    Task<bool> SoftDeleteAsync(Guid id);

    Task<bool> SoftDeleteAsync(T entity);

    Task<bool> SoftDeleteAll(Guid[] ids);

    Task<bool> DeleteAll(Expression<Func<T, bool>> predicate);
}
