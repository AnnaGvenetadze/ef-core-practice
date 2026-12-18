using TourAgency.Entities;
using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourCityRepository : BaseRepository<TourCity>, ITourCityRepository
{
    public TourCityRepository(TourAgencyDbContext context) : base(context)
    {
    }
}