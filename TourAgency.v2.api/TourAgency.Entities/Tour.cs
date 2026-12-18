using TourAgency.Entities.interfaces;

namespace TourAgency.Entities;

public class Tour : ISoftDeletable
{
    public int TourId { get; set; }
    public string TourName { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public string TourCode { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxParticipants { get; set; }
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public ICollection<TouristTour> TouristTour { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
}