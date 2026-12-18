namespace TourAgency.Entities;

public class HotelExtraService
{
    public int HotelExtraServiceId { get; set; }
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;
    public int ExtraServiceId { get; set; }
    public ExtraService ExtraService { get; set; } = null!;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
}