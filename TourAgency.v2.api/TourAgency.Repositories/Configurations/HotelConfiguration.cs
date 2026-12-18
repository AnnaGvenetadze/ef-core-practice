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
        e.Property(x => x.Stars).HasColumnType("tinyint");
        e.Property(x => x.PricePerDay).HasColumnType("money");
        e.Property(x => x.MealsIncluded).HasColumnType("bit").HasDefaultValueSql("0").HasSentinel(true);
        e.Property(x => x.CreateDate).HasColumnType("date").HasDefaultValueSql("GETDATE()");
        e.Property(x => x.UpdateDate).HasColumnType("date");
        e.Property(x => x.IsActive).HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
    }
}