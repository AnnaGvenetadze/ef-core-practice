using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class CityRepository :  BaseRepository<City>, ICityRepository
{
    public CityRepository(TourAgencyDbContext context, UnitOfWorkState state) 
        : base(context, state)
    {
    }
}