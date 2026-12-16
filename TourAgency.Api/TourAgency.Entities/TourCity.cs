namespace TourAgency.Entities;

public class TourCity
{
    public int TourCityId { get; set; }
    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;
    public int Days { get; set; }
    public int VisitOrder { get; set; }
}