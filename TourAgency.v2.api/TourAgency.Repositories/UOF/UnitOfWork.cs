using Microsoft.EntityFrameworkCore.Storage;
using TourAgency.Repositories.Interfaces.Repository;
using TourAgency.Repositories.Interfaces.UOF;
using TourAgency.Repositories.Repositories;

namespace TourAgency.Repositories.UOF;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly TourAgencyDbContext _dbContext;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;

    private readonly Lazy<CityRepository> _cityRepository;
    private readonly Lazy<CountryRepository> _countryRepository;
    private readonly Lazy<HotelRepository> _hotelRepository;
    private readonly Lazy<TourCityRepository> _tourCityRepository;
    private readonly Lazy<TouristRepository> _touristRepository;
    private readonly Lazy<TouristTourRepository> _touristTourRepository;
    private readonly Lazy<TourRepository> _tourRepository;
    private readonly Lazy<ExtraServiceRepository> _extraServiceRepository;
    private readonly Lazy<HotelExtraServiceRepository> _hotelExtraServiceRepository;
    
    public UnitOfWork(TourAgencyDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _cityRepository = new Lazy<CityRepository>(() => new CityRepository(dbContext));
        _countryRepository = new Lazy<CountryRepository>(() => new CountryRepository(dbContext));
        _hotelRepository = new Lazy<HotelRepository>(() => new HotelRepository(dbContext));
        _tourCityRepository = new Lazy<TourCityRepository>(() => new TourCityRepository(dbContext));
        _touristRepository = new Lazy<TouristRepository>(() => new TouristRepository(dbContext));
        _touristTourRepository = new Lazy<TouristTourRepository>(() => new TouristTourRepository(dbContext));
        _tourRepository = new Lazy<TourRepository>(() => new TourRepository(dbContext));
        _extraServiceRepository = new Lazy<ExtraServiceRepository>(() => new ExtraServiceRepository(dbContext));
        _hotelExtraServiceRepository = new Lazy<HotelExtraServiceRepository>(() => new HotelExtraServiceRepository(dbContext));
    }

    private T GetRepository<T>(Lazy<T> repository) where T : class
    {
        ThrowIfDisposed();
        return repository.Value;
    }

    public ICityRepository CityRepository => GetRepository(_cityRepository);
    public ICountryRepository CountryRepository => GetRepository(_countryRepository);
    public IHotelRepository HotelRepository => GetRepository(_hotelRepository);
    public ITourCityRepository TourCityRepository => GetRepository(_tourCityRepository);
    public ITouristRepository TouristRepository => GetRepository(_touristRepository);
    public ITouristTourRepository TouristTourRepository => GetRepository(_touristTourRepository);
    public ITourRepository TourRepository => GetRepository(_tourRepository);
    public IExtraServiceRepository ExtraServiceRepository => GetRepository(_extraServiceRepository);
    public IHotelExtraServiceRepository HotelExtraServiceRepository => GetRepository(_hotelExtraServiceRepository);

    public int SaveChanges()
    {
        ThrowIfDisposed();
        return _dbContext.SaveChanges();
    }

    public void BeginTransaction()
    {
        ThrowIfDisposed();

        if (_transaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }

        _transaction = _dbContext.Database.BeginTransaction();
    }

    public void Commit()
    {
        ThrowIfDisposed();
        if (_transaction == null)
            throw new InvalidOperationException("No transaction in progress.");

        try
        {
            _dbContext.SaveChanges();
            _transaction.Commit();
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Rollback()
    {
        ThrowIfDisposed();
        if (_transaction == null)
            return;

        _transaction.Rollback();
        _transaction.Dispose();
        _transaction = null;

        _dbContext.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            DisposeIfCreated(_cityRepository);
            DisposeIfCreated(_countryRepository);
            DisposeIfCreated(_hotelRepository);
            DisposeIfCreated(_tourCityRepository);
            DisposeIfCreated(_touristRepository);
            DisposeIfCreated(_touristTourRepository);
            DisposeIfCreated(_tourRepository);
            DisposeIfCreated(_extraServiceRepository);
            DisposeIfCreated(_hotelExtraServiceRepository);

            _transaction?.Dispose();
            _transaction = null;
        }

        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(UnitOfWork));
    }

    private static void DisposeIfCreated<T>(Lazy<T> repository) where T : class, IDisposable
    {
        if (repository.IsValueCreated)
            repository.Value.Dispose();
    }
}