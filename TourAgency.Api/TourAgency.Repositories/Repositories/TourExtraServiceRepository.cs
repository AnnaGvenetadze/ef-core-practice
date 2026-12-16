using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourExtraServiceRepository
    : BaseRepository<TourExtraService>, ITourExtraServiceRepository
{
    public TourExtraServiceRepository(TourAgencyDbContext context)
        : base(context)
    {
    }
}