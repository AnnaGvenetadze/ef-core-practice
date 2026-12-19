using Microsoft.EntityFrameworkCore.Storage;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.Repositories;

namespace TourAgency.Repositories.UOF;

internal sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly UnitOfWorkState _uowState = new();
    private readonly TourAgencyDbContext _dbContext;
    private IDbContextTransaction? _transaction;
    private readonly Lazy<CityRepository> _cityRepository;
    private readonly Lazy<CountryRepository> _countryRepository;
    private readonly Lazy<HotelRepository> _hotelRepository;
    private readonly Lazy<TourCityRepository> _tourCityRepository;
    private readonly Lazy<TouristRepository> _touristRepository;
    private readonly Lazy<TouristTourRepository> _touristTourRepository;
    private readonly Lazy<TourRepository> _tourRepository;
    private readonly Lazy<TourExtraServiceRepository> _tourExtraServiceRepository;
    private readonly Lazy<ExtraServiceRepository> _extraServiceRepository;

    public UnitOfWork(TourAgencyDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _cityRepository = new Lazy<CityRepository>(() => new CityRepository(dbContext, _uowState));
        _countryRepository = new Lazy<CountryRepository>(() => new CountryRepository(dbContext, _uowState));
        _hotelRepository = new Lazy<HotelRepository>(() => new HotelRepository(dbContext, _uowState));
        _tourCityRepository = new Lazy<TourCityRepository>(() => new TourCityRepository(dbContext, _uowState));
        _touristRepository = new Lazy<TouristRepository>(() => new TouristRepository(dbContext, _uowState));
        _touristTourRepository = new Lazy<TouristTourRepository>(() => new TouristTourRepository(dbContext, _uowState));
        _tourRepository = new Lazy<TourRepository>(() => new TourRepository(dbContext, _uowState));
        _extraServiceRepository = new Lazy<ExtraServiceRepository>(() => new ExtraServiceRepository(dbContext, _uowState));
        _tourExtraServiceRepository = new Lazy<TourExtraServiceRepository>(() => new TourExtraServiceRepository(dbContext, _uowState));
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
    public ITourExtraServiceRepository TourExtraServiceRepository => GetRepository(_tourExtraServiceRepository);
    public IExtraServiceRepository ExtraServiceRepository => GetRepository(_extraServiceRepository);

    public int SaveChanges()
    {
        ThrowIfDisposed();
        return _dbContext.SaveChanges();
    }

    // ef core საერთო DbContext-ის საშუალებით მართავს მიმდინარე ტრანზაქციას (ავტომ. უკავშირებს sql ბრძანებებს),
    // ამიტომ Repository-ებისთვის მისი ცალკე გადაცემა საჭირო არ არის. დაპერში კონტექსტი არაა, რეპოს უნდა გადავცეთ საჭირო ტრანზაქციის რეფ.
    public void BeginTransaction()
    {
        ThrowIfDisposed();
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress.");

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
            _transaction.Rollback();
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
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this); // tells the GC to skip the finalizer ~UnitOfWork() since cleanup is already done, so GC deletes it from RAM on 1st cycle
    }
    
    protected void Dispose(bool disposing)
    {
        if (_uowState.IsDisposed)
            return;

        _uowState.MarkAsDisposed();

        try
        {
            // tx.Commit()-მდე unitOfWork.Dispose()-ის შემთხვევაში
            // ტრანზაქცია გაუქმდება, რა დროსაც შესაძლოა კავშირის ან სხვა შეცდომა წარმოიქმნას.
            _transaction?.Dispose();
        }
        finally
        {
            // Dispose-ის წარუმატებლობის შემთხვევაშიც
            // არ შევინარჩუნოთ გამოუყენებელი ტრანზაქციის რეფერენსი.
            _transaction = null;
        }
    }

    private void ThrowIfDisposed()
    {
        _uowState.ThrowIfDisposed();
    }
}
