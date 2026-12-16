namespace TourAgency.Entities;

public class TourExtraService
{
    public int TourId { get; set; }
    public int ExtraServiceId { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
}
