namespace TourAgency.Entities;

public class Hotel
{
    public int HotelId { get; set; }
    public string HotelName { get; set; } = null!;
    public byte Stars { get; set; }
    public decimal PricePerDay { get; set; }
    public bool MealsIncluded { get; set; }
    public string? ExtraServices { get; set; }
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public ICollection<TourCity> TourCities { get; set; } = null!;
}
