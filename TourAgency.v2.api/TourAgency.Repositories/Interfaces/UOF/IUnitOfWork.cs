using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Interfaces.UOF;

public interface IUnitOfWork : IDisposable
{
    ICityRepository CityRepository { get; }
    ICountryRepository CountryRepository { get; }
    IHotelRepository HotelRepository { get; }
    ITourCityRepository TourCityRepository { get; }
    ITouristRepository TouristRepository { get; }
    ITouristTourRepository TouristTourRepository { get; }
    ITourRepository TourRepository { get; }
    IExtraServiceRepository ExtraServiceRepository { get; }
    IHotelExtraServiceRepository HotelExtraServiceRepository { get; }

    int SaveChanges();
    void BeginTransaction();
    void Commit();
    void Rollback();
}
