using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Repositories;

public class TourAgencyDbContext : DbContext
{
    public DbSet<City> City { get; set; } = null!;
    public DbSet<Country> Country { get; set; } = null!;
    public DbSet<Hotel> Hotels { get; set; } = null!;
    public DbSet<Tour> Tour { get; set; } = null!;
    public DbSet<ExtraService> ExtraServices { get; set; } = null!;
    public DbSet<TourCity> TourCity { get; set; } = null!;
    public DbSet<TourExtraService> TourExtraServices { get; set; } = null!;
    public DbSet<Tourist> Tourist { get; set; } = null!;
    public DbSet<TouristTour> TouristTours { get; set; } = null!;

    public TourAgencyDbContext(DbContextOptions<TourAgencyDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourAgencyDbContext).Assembly);
    }
}