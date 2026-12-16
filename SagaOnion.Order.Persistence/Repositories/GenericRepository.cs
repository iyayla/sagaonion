using Microsoft.EntityFrameworkCore;
using SagaOnion.Order.Application.Contracts.Repositories;
using SagaOnion.Order.Domain.Entities;
using System.Linq.Expressions;
using System.Reflection;

namespace SagaOnion.Order.Persistence.Repositories;

public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : BaseEntity
{
    protected AppDbContext _dbContext = context;
    private readonly DbSet<T> _dataSet = context.Set<T>();

    public async Task<List<T>> FindAll(Expression<Func<T, bool>> predicate) => await _dataSet.Where(predicate).ToListAsync();

    public IQueryable<T> FindAllAsQueryable(Expression<Func<T, bool>> predicate) => _dataSet.Where(predicate);

    public async Task<List<T>> FindAllAsync() => await _dataSet.Where(r => !r.IsDeleted).ToListAsync();

    public async Task<T[]> FindAllAsync(Expression<Func<T, bool>> predicate) => await _dataSet.Where(predicate).ToArrayAsync();

    public async Task<T?> FindAsync(Expression<Func<T, bool>> predicate) => await _dataSet.FirstOrDefaultAsync(predicate);

    public async Task<T?> FindAsync(Guid id) => await _dataSet.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<T?> FindAsyncWithInclude(Guid id, params Expression<Func<T, object>>[] includes) =>
        await includes.Aggregate(_dataSet.Where(x => x.Id == id).AsQueryable(), (current, includeProperty) => current.Include(includeProperty)).FirstOrDefaultAsync();

    public async Task<T?> FindAsyncWithInclude(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes) =>
        await includes.Aggregate(_dataSet.Where(predicate).AsQueryable(), (current, includeProperty) => current.Include(includeProperty)).FirstOrDefaultAsync();

    public async Task<T?> FindDateOrderedAsync(Expression<Func<T, bool>> predicate, bool isDesc) =>
        isDesc
        ?
        await _dataSet.OrderByDescending(x => x.DateCreated).FirstOrDefaultAsync(predicate)
        :
        await _dataSet.OrderBy(x => x.DateCreated).FirstOrDefaultAsync(predicate)
        ;

    public async Task<Guid?> FindIdentity(Expression<Func<T, bool>> predicate) => (await _dataSet.Where(predicate).Select(x => x.Id).FirstOrDefaultAsync());

    public async Task<Guid[]> FindIdentities(Expression<Func<T, bool>> predicate) => await _dataSet.Where(predicate).Select(x => x.Id).ToArrayAsync();

    public IQueryable<T> FindAllWithInclude(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dataSet.Where(predicate).AsQueryable();
        return includes.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));
    }

    public async Task<List<T>> FindAllWithIncludeList(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dataSet.Where(predicate).AsQueryable();
        return await includes.Aggregate(query, (current, includeProperty) => current.Include(includeProperty)).ToListAsync();
    }

    public IQueryable<T> FindAllOrderedWithInclude(bool isDesc, int takeCount, Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query =
            isDesc
            ?
            _dataSet.Where(predicate).OrderByDescending(x => x.DateCreated).Take(takeCount).AsQueryable()
            :
            _dataSet.Where(predicate).OrderBy(x => x.DateCreated).Take(takeCount).AsQueryable()
            ;
        return includes.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => await _dataSet.AnyAsync(predicate);

    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate) => await _dataSet.CountAsync(predicate);

    public async Task<Guid> UpsertAsync(T entity, Guid? id = null)
    {
        if (id.HasValue)
        {
            var currentRec = await FindAsync(id.Value);
            if (currentRec == null)
                throw new InvalidOperationException($"No item was found to update with Id of {id} at UpsertAsync");

            entity.Id = id.Value;
            entity.DateModified = DateTime.UtcNow;
            _dbContext.Entry(currentRec).CurrentValues.SetValues(entity);
            _dbContext.Entry(currentRec).State = EntityState.Modified;
        }
        else
        {
            entity.DateCreated = DateTime.UtcNow;
            entity.DateModified = DateTime.UtcNow;
            await _dataSet.AddAsync(entity);
        }

        if (await _dbContext.SaveChangesAsync() > 0)
            return entity.Id;

        throw new InvalidOperationException($"Update request failed at UpsertAsync.");
    }

    public async Task<bool> UpsertListAsync(List<T> entities, Guid?[]? ids = null)
    {
        if (ids == null)
        {
            entities.ForEach(
                x =>
                {
                    x.DateCreated = DateTime.UtcNow;
                    x.DateModified = DateTime.UtcNow;
                });
            await _dbContext.AddRangeAsync(entities);
            return await _dbContext.SaveChangesAsync() > 0;
        }

        for (int i = 0; i < entities.Count; i++)
            await UpsertAsync(entities[i], ids[i]);

        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateSingleProperty(Expression<Func<T, bool>> predicate, string propertyName, object propertyValue)
    {
        foreach (var item in await FindAll(predicate))
        {
            var propInfo = item.GetType().GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (propInfo == null)
                new ArgumentException($"{propertyName} is not a know property at UpdateSingleProperty");

            propInfo!.SetValue(item, Convert.ChangeType(propertyValue, propInfo.PropertyType));
        }

        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        _dbContext.Remove(await _dataSet.FirstAsync(x => x.Id == id));
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var currentRec = await FindAsync(id);
        if (currentRec == null)
            return false;

        currentRec.IsDeleted = true;
        currentRec.DateModified = DateTime.UtcNow;

        return await UpsertAsync(currentRec, id) != Guid.Empty;
    }

    public async Task<bool> SoftDeleteAsync(
        T entity
        )
    {
        entity.IsDeleted = true;
        entity.DateModified = DateTime.UtcNow;
        _dbContext.Entry(entity).CurrentValues.SetValues(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;

        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> SoftDeleteAll(Guid[] ids)
    {
        var entities = from item in _dataSet
                       where ids.Contains(item.Id) && !item.IsDeleted
                       select item;

        if (await entities.CountAsync() != ids.Length)
            return false;

        await entities.ForEachAsync(entity =>
        {
            entity.IsDeleted = true;
            entity.DateModified = DateTime.UtcNow;
        });

        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAll(Expression<Func<T, bool>> predicate)
    {
        _dbContext.RemoveRange(_dataSet.Where(predicate).AsEnumerable());
        return await _dbContext.SaveChangesAsync() > 0;
    }
}
