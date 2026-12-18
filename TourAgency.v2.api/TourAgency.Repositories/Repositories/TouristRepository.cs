using TourAgency.Entities;
using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext dbContext) : base(dbContext)
    {
    }
}