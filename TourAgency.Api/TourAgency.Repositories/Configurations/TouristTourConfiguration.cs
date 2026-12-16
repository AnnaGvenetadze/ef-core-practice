using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TouristTourConfiguration : IEntityTypeConfiguration<TouristTour>
{
    public void Configure(EntityTypeBuilder<TouristTour> e)
    {
        e.HasKey(x => x.TripId);
        e.Property(x => x.DepartureDate).HasColumnType("date");
        e.Property(x => x.ArrivalDate).HasColumnType("date");
    }
}