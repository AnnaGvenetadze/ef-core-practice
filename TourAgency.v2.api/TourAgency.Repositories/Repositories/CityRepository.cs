using TourAgency.Entities;
using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Repositories;

internal sealed class CityRepository :  BaseRepository<City>, ICityRepository
{
    public CityRepository(TourAgencyDbContext context) : base(context)
    {
    }
}