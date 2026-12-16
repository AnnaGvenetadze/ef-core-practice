using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class CountryRepository : BaseRepository<Country>, ICountryRepository
{
    public CountryRepository(TourAgencyDbContext context) : base(context)
    {
    }
}