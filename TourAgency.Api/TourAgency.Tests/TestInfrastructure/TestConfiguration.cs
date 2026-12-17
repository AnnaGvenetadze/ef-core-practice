using Microsoft.Extensions.Configuration;

namespace TourAgency.Tests.Infrastructure;

internal static class TestConfiguration
{
    private static readonly IConfiguration _configuration =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("testsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

    public static string ConnectionString => 
        _configuration.GetConnectionString("TourAgency")
            ?? throw new InvalidOperationException("TourAgency connection string is missing.");
}