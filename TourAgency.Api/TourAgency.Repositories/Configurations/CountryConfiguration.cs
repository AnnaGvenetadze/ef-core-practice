using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> e)
    {
        e.HasKey(x => x.CountryId);
        e.Property(x => x.CountryName).IsRequired().HasMaxLength(100);
        e.HasIndex(x => x.CountryName).IsUnique();
    }
}