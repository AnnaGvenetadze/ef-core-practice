using TourAgency.Entities.interfaces;

namespace TourAgency.Entities;

public class Country : ISoftDeletable
{
    public int CountryId { get; set; }
    public string CountryName { get; set; } = null!;
    public ICollection<City> Cities { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
}
