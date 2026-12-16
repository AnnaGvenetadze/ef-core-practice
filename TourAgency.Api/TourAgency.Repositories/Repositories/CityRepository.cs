using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class CityRepository :  BaseRepository<City>, ICityRepository
{
    public CityRepository(TourAgencyDbContext context) : base(context)
    {
    }
}