using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristTourRepository : BaseRepository<TouristTour>, ITouristTourRepository
{
    public TouristTourRepository(TourAgencyDbContext context, UnitOfWorkState state)
        : base(context, state)
    {
    }
}