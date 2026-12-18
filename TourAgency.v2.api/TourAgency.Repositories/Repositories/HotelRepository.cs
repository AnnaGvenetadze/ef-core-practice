using TourAgency.Entities;
using TourAgency.Repositories.Interfaces.Repository;

namespace TourAgency.Repositories.Repositories;

internal sealed class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(TourAgencyDbContext context) : base(context)
    {
    }
}