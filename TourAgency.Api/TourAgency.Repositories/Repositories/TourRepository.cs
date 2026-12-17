using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourRepository : BaseRepository<Tour>, ITourRepository
{
    public TourRepository(TourAgencyDbContext context, UnitOfWorkState state)
        : base(context, state)
    {
    }
}