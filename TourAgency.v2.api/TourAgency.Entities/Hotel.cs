using TourAgency.Entities.interfaces;

namespace TourAgency.Entities;

public class Hotel : ISoftDeletable
{
    public int HotelId { get; set; }
    public string HotelName { get; set; } = null!;
    public byte Stars { get; set; }
    public decimal PricePerDay { get; set; }
    public bool MealsIncluded { get; set; }
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public ICollection<HotelExtraService> HotelExtraServices { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
}