using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourCityRepository : BaseRepository<TourCity>, ITourCityRepository
{
    public TourCityRepository(TourAgencyDbContext context, UnitOfWorkState state)
        : base(context, state)
    {
    }
}