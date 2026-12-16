using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext dbContext) : base(dbContext)
    {
    }
}