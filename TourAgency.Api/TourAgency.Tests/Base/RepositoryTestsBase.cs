using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TourAgency.Repositories;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.Registrations;
using TourAgency.Tests.Infrastructure;

namespace TourAgency.Tests.Bases;


public abstract class RepositoryTestsBase
{
    private ServiceProvider _serviceProvider = null!;
    private IServiceScope _scope = null!;

    protected static readonly string ConnectionString = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("testsettings.json")
        .Build()
        .GetConnectionString("TourAgency")!;
    protected SeedData Seed = null!;
    protected IUnitOfWork UnitOfWork = null!;

    [SetUp]
    public void Setup()
    {
        using (var seedScope = _serviceProvider.CreateScope())
        {
            var ctx = seedScope.ServiceProvider
                .GetRequiredService<TourAgencyDbContext>();

            DatabaseCleaner.Clear(ctx);
            Seed = DatabaseSeeder.Seed(ctx);
        }

        _scope = _serviceProvider.CreateScope();

        UnitOfWork = _scope.ServiceProvider
            .GetRequiredService<IUnitOfWork>();
    }

    [TearDown]
    public void TearDown()
    {
        _scope?.Dispose();
        _scope = null;
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        var services = new ServiceCollection();

        services.AddRepositories(ConnectionString);

        _serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });

        using var scope = _serviceProvider.CreateScope();

        var ctx = scope.ServiceProvider
            .GetRequiredService<TourAgencyDbContext>();

        ctx.Database.EnsureCreated();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();

            var ctx = scope.ServiceProvider
                .GetRequiredService<TourAgencyDbContext>();

            DatabaseCleaner.Clear(ctx);
        }
        finally
        {
            _serviceProvider?.Dispose();
        }
    }
}