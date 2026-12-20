using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TourAgency.Repositories;

public class TourAgencyDbContextFactory
    : IDesignTimeDbContextFactory<TourAgencyDbContext>
{
    public TourAgencyDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("TOURAGENCY_CONNECTION_STRING")
            ?? throw new InvalidOperationException("Connection string is missing.");

        var options = new DbContextOptionsBuilder<TourAgencyDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TourAgencyDbContext(options);
    }
}