namespace TourAgency.Repositories.Interfaces;

public interface IUnitOfWork
{
    ICityRepository CityRepository { get; }
    ICountryRepository CountryRepository { get; }
    IHotelRepository HotelRepository { get; }
    ITourCityRepository TourCityRepository { get; }
    ITouristRepository TouristRepository { get; }
    ITouristTourRepository TouristTourRepository { get; }
    ITourRepository TourRepository { get; }
    IExtraServiceRepository ExtraServiceRepository { get; }
    ITourExtraServiceRepository TourExtraServiceRepository { get; }

    int SaveChanges();
    void BeginTransaction();
    void Commit();
    void Rollback();
}
