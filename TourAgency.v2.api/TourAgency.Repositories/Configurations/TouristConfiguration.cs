using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TouristConfiguration : IEntityTypeConfiguration<Tourist>
{
    public void Configure(EntityTypeBuilder<Tourist> e)
    {
        e.HasKey(x => x.TouristId);
        e.Property(x => x.FirstName).IsRequired().HasMaxLength(50);
        e.Property(x => x.LastName).IsRequired().HasMaxLength(50);
        e.Property(x => x.PersonalNumber).IsRequired().HasMaxLength(11).IsFixedLength().IsUnicode(false);
        e.HasIndex(x => x.PersonalNumber).IsUnique();
        e.Property(x => x.Phone).IsRequired().HasMaxLength(30);
        e.Property(x => x.BirthDate).HasColumnType("date");
        e.Property(x => x.CreateDate).HasColumnType("date").HasDefaultValueSql("GETDATE()");
        e.Property(x => x.UpdateDate).HasColumnType("date");
        e.Property(x => x.IsActive).HasColumnType("bit").HasDefaultValueSql("1").HasSentinel(true);
    }
}