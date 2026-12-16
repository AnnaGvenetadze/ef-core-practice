namespace TourAgency.Entities;

public class TouristTour
{
    public int TripId { get; set; }

    public int TouristId { get; set; }
    public Tourist Tourist { get; set; } = null!;
    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;

    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
}
