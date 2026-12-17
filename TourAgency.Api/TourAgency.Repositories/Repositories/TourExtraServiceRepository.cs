using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourExtraServiceRepository
    : BaseRepository<TourExtraService>, ITourExtraServiceRepository
{
    public TourExtraServiceRepository(TourAgencyDbContext context, UnitOfWorkState state)
        : base(context, state)
    {
    }
}