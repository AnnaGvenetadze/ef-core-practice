namespace TourAgency.Entities;

public class City
{
    public int CityId { get; set; }
    public string CityName { get; set; } = null!;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public ICollection<Hotel> Hotels { get; set; } = null!;
    public ICollection<TourCity> TourCities { get; set; } = null!;
}
