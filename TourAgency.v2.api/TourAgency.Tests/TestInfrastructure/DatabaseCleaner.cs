using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories;

namespace TourAgency.Tests.Infrastructure;

public static class DatabaseCleaner
{
    public static void Clear(TourAgencyDbContext ctx)
    {
        AssertIsTestDatabase(ctx);

        using var tx = ctx.Database.BeginTransaction();

        ctx.Set<TouristTour>().ExecuteDelete();
        ctx.Set<TourCity>().ExecuteDelete();
        ctx.Set<HotelExtraService>().ExecuteDelete();
        ctx.Set<Tourist>().ExecuteDelete();
        ctx.Set<Tour>().ExecuteDelete();
        ctx.Set<ExtraService>().ExecuteDelete();
        ctx.Set<Hotel>().ExecuteDelete();
        ctx.Set<City>().ExecuteDelete();
        ctx.Set<Country>().ExecuteDelete();

        ResetIdentity<TouristTour>(ctx);
        ResetIdentity<TourCity>(ctx);
        ResetIdentity<HotelExtraService>(ctx);
        ResetIdentity<Tourist>(ctx);
        ResetIdentity<Tour>(ctx);
        ResetIdentity<ExtraService>(ctx);
        ResetIdentity<Hotel>(ctx);
        ResetIdentity<City>(ctx);
        ResetIdentity<Country>(ctx);

        tx.Commit();
    }

    private static void AssertIsTestDatabase(TourAgencyDbContext ctx)
    {
        var name = ctx.Database.GetDbConnection().Database;
        if (!name.Contains("Test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"'{name}' is not a test database.");
    }

    // IF EXISTS: on a table that never had a row, RESEED 0 would make the first Id 0 instead of 1.
    private static void ResetIdentity<TEntity>(TourAgencyDbContext ctx) where TEntity : class
    {
        var entityType = ctx.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} is not part of the EF model.");

        var table = $"[{entityType.GetSchema() ?? "dbo"}].[{entityType.GetTableName()}]";

#pragma warning disable EF1002
        ctx.Database.ExecuteSqlRaw($@"
            IF EXISTS (SELECT 1 FROM sys.identity_columns
                       WHERE object_id = OBJECT_ID(N'{table}') AND last_value IS NOT NULL)
                DBCC CHECKIDENT (N'{table}', RESEED, 0) WITH NO_INFOMSGS;");
#pragma warning restore EF1002
    }
}