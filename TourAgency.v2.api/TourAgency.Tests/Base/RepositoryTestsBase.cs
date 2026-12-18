using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories;
using TourAgency.Repositories.Interfaces.UOF;
using TourAgency.Repositories.UOF;
using TourAgency.Tests.Configuration;
using TourAgency.Tests.Infrastructure;

namespace TourAgency.Tests.Bases;

public abstract class RepositoryTestsBase
{
    protected static readonly string ConnectionString = ConfigurationManager.ConnectionString_repositoryDB;

    protected SeedData Seed = null!;
    protected IUnitOfWork UnitOfWork = null!;

    [SetUp]
    public void Setup()
    {
        using var ctx = CreateContext();
        DatabaseCleaner.Clear(ctx);
        Seed = DatabaseSeeder.Seed(ctx);

        UnitOfWork = UnitOfWorkFactory.Create(ConnectionString);
    }

    [TearDown]
    public void TearDown()
    {
        UnitOfWork.Dispose();
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        using var ctx = CreateContext();
        ctx.Database.EnsureCreated();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        using var ctx = CreateContext();
        DatabaseCleaner.Clear(ctx);
    }

    protected static TourAgencyDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TourAgencyDbContext>().UseSqlServer(ConnectionString).Options);
}