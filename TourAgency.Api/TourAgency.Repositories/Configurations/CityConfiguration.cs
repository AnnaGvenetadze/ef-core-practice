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
    }
}