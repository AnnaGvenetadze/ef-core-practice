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
        e.Property(x => x.StartDate).HasColumnType("date");
        e.Property(x => x.EndDate).HasColumnType("date");
        e.Property(x => x.CreateDate).HasColumnType("date").HasDefaultValueSql("GETDATE()");
        e.Property(x => x.UpdateDate).HasColumnType("date");
        e.Property(x => x.IsActive).HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
    }
}
