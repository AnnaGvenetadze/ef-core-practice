using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> e)
    {
        e.HasKey(x => x.CityId);
        e.Property(x => x.CityName).IsRequired().HasMaxLength(100);
        e.Property(x => x.CreateDate).HasColumnType("date").HasDefaultValueSql("GETDATE()");
        e.Property(x => x.UpdateDate).HasColumnType("date");
        e.Property(x => x.IsActive).HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
    }
}