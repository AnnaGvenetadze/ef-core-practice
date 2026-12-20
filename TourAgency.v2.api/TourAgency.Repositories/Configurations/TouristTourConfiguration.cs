using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TouristTourConfiguration : IEntityTypeConfiguration<TouristTour>
{
    public void Configure(EntityTypeBuilder<TouristTour> e)
    {
        // მხოლოდ ეს თუა კომპოზიტური ქის გარეშე შეიძლება 2 ჯერ აიღო იგივე თარიღის ტური
        e.HasKey(x => x.TripId);
        e.Property(x => x.DepartureDate).HasColumnType("date");
        e.Property(x => x.ArrivalDate).HasColumnType("date");
        // კომპ. ქი
        e.HasIndex(x => new
        {
            x.TouristId,
            x.TourId,
            x.DepartureDate
        }).IsUnique();

        e.ToTable(t =>
            t.HasCheckConstraint(
                "CK_TouristTour_Dates",
                "[ArrivalDate] >= [DepartureDate]"));
    }
}