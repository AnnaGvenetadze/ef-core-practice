using TourAgency.Entities.interfaces;

namespace TourAgency.Entities;

public class City : ISoftDeletable
{
    public int CityId { get; set; }
    public string CityName { get; set; } = null!;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public ICollection<Hotel> Hotels { get; set; } = null!;
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
}
