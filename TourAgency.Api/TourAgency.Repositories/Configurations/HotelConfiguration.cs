using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> e)
    {
        e.HasKey(x => x.HotelId);
        e.Property(x => x.HotelName).IsRequired().HasMaxLength(100);
        e.Property(x => x.ExtraServices).HasMaxLength(500);
        e.Property(x => x.PricePerDay).HasPrecision(10, 2);
    }
}