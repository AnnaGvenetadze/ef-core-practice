namespace TourAgency.Entities;

public class Tour
{
    public int TourId { get; set; }
    public string TourName { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string TourCode { get; set; } = null!;
    public int MaxParticipants { get; set; }
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public ICollection<TouristTour> TouristTour { get; set; } = null!;
}
