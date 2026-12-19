using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal abstract class BaseRepository<T> : IBaseRepositories<T> where T : class
{
    private readonly DbSet<T> _dbSet;
    private readonly UnitOfWorkState _uowState;

    public BaseRepository(TourAgencyDbContext context, UnitOfWorkState state)
    {
        ArgumentNullException.ThrowIfNull(context);
        _uowState = state ?? throw new ArgumentNullException(nameof(state));
    
        _uowState.ThrowIfDisposed();
    
        _dbSet = context.Set<T>();
    }

    
// რეპო სთეითის შეუმოწმებლად რომ არ ამუშავდეს
    protected DbSet<T> DbSet
    {
        get
        {
            _uowState.ThrowIfDisposed();
            return _dbSet;
        }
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


    public virtual void Insert(T enitity)
    {
        ArgumentNullException.ThrowIfNull(enitity);

        DbSet.Add(enitity);
    }


    public virtual void Update(T enitity)
    {
        ArgumentNullException.ThrowIfNull(enitity);

        DbSet.Update(enitity);
    }


    public virtual void Delete(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        var entity = GetById(id);
        DbSet.Remove(entity);
    }
}
