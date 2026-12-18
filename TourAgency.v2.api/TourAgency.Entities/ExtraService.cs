using TourAgency.Entities.interfaces;

namespace TourAgency.Entities;

public class ExtraService : ISoftDeletable
{
    public int ExtraServiceId { get; set; }
    public string ServiceName { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<HotelExtraService> HotelExtraServices { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
}