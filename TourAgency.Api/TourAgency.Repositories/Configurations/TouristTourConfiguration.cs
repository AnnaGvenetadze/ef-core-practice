using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TouristTourConfiguration : IEntityTypeConfiguration<TouristTour>
{
    public void Configure(EntityTypeBuilder<TouristTour> e)
    {
        e.HasKey(x => x.TripId);

        e.ToTable("TouristTours", t =>
        {
            t.HasCheckConstraint(
                "CK_TouristTours_Dates",
                "[ArrivalDate] >= [DepartureDate]");
        });
    }
}