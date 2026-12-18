using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TourCityConfiguration : IEntityTypeConfiguration<TourCity>
{
    public void Configure(EntityTypeBuilder<TourCity> e)
    {
        e.HasKey(x => x.TourCityId);
        e.HasIndex(x => new { x.TourId, x.CityId }).IsUnique();
        e.HasIndex(x => new { x.TourId, x.VisitOrder }).IsUnique();

        e.HasOne(x => x.City).WithMany(c => c.TourCities).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(x => x.Hotel).WithMany(h => h.TourCities).HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Restrict);
    }
}