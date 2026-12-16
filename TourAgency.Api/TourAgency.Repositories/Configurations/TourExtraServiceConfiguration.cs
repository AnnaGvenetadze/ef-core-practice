using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TourExtraServiceConfiguration
    : IEntityTypeConfiguration<TourExtraService>
{
    public void Configure(EntityTypeBuilder<TourExtraService> e)
    {
        e.HasKey(x => new { x.TourId, x.ExtraServiceId });

        e.Property(x => x.Price).HasColumnType("money");
        e.Property(x => x.IsAvailable).HasDefaultValue(true);

        e.HasOne<Tour>().WithMany().HasForeignKey(x => x.TourId);
        e.HasOne<ExtraService>().WithMany().HasForeignKey(x => x.ExtraServiceId);

        e.ToTable("TourExtraServices", table =>
        {
            table.HasCheckConstraint(
                "CK_TourExtraServices_Price",
                "[Price] >= 0");

            table.HasCheckConstraint(
                "CK_TourExtraServices_IsAvailable",
                "[IsAvailable] IN (0, 1)");
        });
    }
}