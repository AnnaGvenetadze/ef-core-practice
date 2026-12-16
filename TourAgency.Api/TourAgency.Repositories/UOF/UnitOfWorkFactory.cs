using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.UOF;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(string connection)
    {
        var option = new DbContextOptionsBuilder<TourAgencyDbContext>()
            .UseSqlServer(connection)
            .Options;

        return new UnitOfWork(new TourAgencyDbContext(option));
    }
}