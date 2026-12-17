using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal abstract class BaseRepository<T> : IBaseRepositories<T> where T : class
{
    private readonly TourAgencyDbContext _dbContext;
    private readonly UnitOfWorkState _uowState;

    public BaseRepository(TourAgencyDbContext context, UnitOfWorkState state)
    {
        _dbContext = context ?? throw new ArgumentNullException(nameof(context));
        _uowState = state ?? throw new ArgumentNullException(nameof(state));
    }

    // რეპო სთეითის შეუმოწმებლად რომ არ ამუშავდეს
    protected TourAgencyDbContext Context
    {
        get
        {
            _uowState.ThrowIfDisposed();
            return _dbContext;
        }
    }


    protected DbSet<T> _dbSet => Context.Set<T>();


    public virtual T GetById(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        return _dbSet.Find(id)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} with id '{id}' was not found.");
    }


    public virtual IEnumerable<T> GetAll()
    {
       return _dbSet.AsNoTracking().ToList();
    }


    public virtual IEnumerable<T> Search(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.AsNoTracking().Where(predicate).ToList();
    }


    public virtual void Insert(T enitity)
    {
        ArgumentNullException.ThrowIfNull(enitity);

        _dbSet.Add(enitity);
    }


    public virtual void Update(T enitity)
    {
        ArgumentNullException.ThrowIfNull(enitity);

        _dbSet.Update(enitity);
    }


    public virtual void Delete(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        var entity = GetById(id);
        _dbSet.Remove(entity);
    }
}