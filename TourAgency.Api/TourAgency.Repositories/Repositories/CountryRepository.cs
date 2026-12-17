using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Repositories;

internal sealed class CountryRepository : BaseRepository<Country>, ICountryRepository
{
    public CountryRepository(TourAgencyDbContext context, UnitOfWorkState state)
        : base(context, state)
    {
    }
}