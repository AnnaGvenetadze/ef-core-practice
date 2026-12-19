using Microsoft.Extensions.Configuration;

namespace TourAgency.Tests.Configuration;

internal static class ConfigurationManager
{
    private static readonly IConfiguration Configuration =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("testsettings.json", optional: true)
            .AddEnvironmentVariables(prefix: "TOURAGENCY_TEST_") // ტერმინალიდან ქონექშენის შეტანა
            .Build();

    public static string ConnectionString_repositoryDB =>
        Configuration.GetConnectionString("TourAgency")
        ?? throw new InvalidOperationException("Connection string 'TourAgency' was not found in testsettings.json.");
}