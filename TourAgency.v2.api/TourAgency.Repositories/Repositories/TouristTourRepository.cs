using TourAgency.Entities;
using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristTourRepository : BaseRepository<TouristTour>, ITouristTourRepository
{
    public TouristTourRepository(TourAgencyDbContext dbContext) : base(dbContext)
    {
    }
}