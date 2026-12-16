using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    public void Configure(EntityTypeBuilder<Tour> e)
    {
        e.HasKey(x => x.TourId);
        e.Property(x => x.TourName).IsRequired().HasMaxLength(150);
        e.Property(x => x.TourCode).IsRequired().HasMaxLength(5).IsFixedLength().IsUnicode(false);
        e.HasIndex(x => x.TourCode).IsUnique();
        e.Property(x => x.TotalPrice).HasColumnType("money");

        e.ToTable("Tours", table =>
        {
            table.HasCheckConstraint(
                "CK_Tours_Dates",
                "[EndDate] >= [StartDate]");

            table.HasCheckConstraint(
                "CK_Tours_MaxParticipants",
                "[MaxParticipants] > 0");
        });
    }
}
