using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TourAgency.Entities.interfaces;
using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Repositories;

internal abstract class BaseRepository<T> : IBaseRepositories<T>, IDisposable where T : class
{
    private readonly DbSet<T> _set;
    private bool _disposed;

    protected DbSet<T> DbSet => _disposed
        ? throw new ObjectDisposedException(GetType().Name)
        : _set;


    public BaseRepository(TourAgencyDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _set = context.Set<T>();
    }


    public virtual T GetById(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        return DbSet.Find(id)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} with id '{id}' was not found.");
    }


    public virtual IEnumerable<T> GetAll()
    {
        return DbSet.AsNoTracking().ToList();
    }


    public virtual IEnumerable<T> Search(Expression<Func<T, bool>> predicate)
    {
        return DbSet.AsNoTracking().Where(predicate).ToList();
    }


    public virtual void Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DbSet.Add(entity);
    }


    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity is IUpdatable item) 
            item.UpdateDate = DateTime.UtcNow;

        DbSet.Update(entity);
    }


    public virtual void Delete(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        var entity = GetById(id);

        if (entity is ISoftDeletable item)
        {
            item.IsActive = false;
            item.UpdateDate = DateTime.UtcNow;
        }
        else
        {
            DbSet.Remove(entity);
        }
    }


    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }


    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        _disposed = true;
        // შექმნილი ობიექტების რეფერენსების = null 
        // (ამ კლასში აღარ გვჭირდება _set = null; რადგან აქ readonly DbSetია)
    }
}