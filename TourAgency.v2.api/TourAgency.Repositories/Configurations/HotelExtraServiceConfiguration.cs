using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class HotelExtraServiceConfiguration : IEntityTypeConfiguration<HotelExtraService>
{
    public void Configure(EntityTypeBuilder<HotelExtraService> e)
    {
        e.HasKey(x => x.HotelExtraServiceId);
        e.Property(x => x.Price).HasColumnType("money");
        e.Property(x => x.IsAvailable).HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
        e.HasIndex(x => new { x.HotelId, x.ExtraServiceId }).IsUnique();
        e.HasOne(x => x.Hotel).WithMany(h => h.HotelExtraServices).HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Cascade);
        e.HasOne(x => x.ExtraService).WithMany(s => s.HotelExtraServices).HasForeignKey(x => x.ExtraServiceId).OnDelete(DeleteBehavior.Restrict);
    }
}