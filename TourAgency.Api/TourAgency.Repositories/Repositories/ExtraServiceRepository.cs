using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class ExtraServiceRepository
    : BaseRepository<ExtraService>, IExtraServiceRepository
{
    public ExtraServiceRepository(TourAgencyDbContext context)
        : base(context)
    {
    }
}