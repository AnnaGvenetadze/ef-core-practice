using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class ExtraServiceRepository
    : BaseRepository<ExtraService>, IExtraServiceRepository
{
    public ExtraServiceRepository(TourAgencyDbContext context, UnitOfWorkState state)
        : base(context, state)
    {
    }
}