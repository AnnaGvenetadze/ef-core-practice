using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> e)
    {
        e.HasKey(x => x.HotelId);
        e.Property(x => x.HotelName).HasMaxLength(100);
        e.Property(x => x.PricePerDay).HasColumnType("money");
        e.Property(x => x.MealsIncluded).HasDefaultValue(true);

        e.ToTable("Hotels", table =>
        {
            table.HasCheckConstraint(
                "CK_Hotels_Stars",
                "[Stars] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_Hotels_PricePerDay",
                "[PricePerDay] >= 0");
        });
    }
}