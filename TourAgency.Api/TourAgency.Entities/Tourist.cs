namespace TourAgency.Entities;

public class Tourist
{
    public int TouristId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string PersonalNumber { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = null!;
    public ICollection<TouristTour> TouristTour { get; set; } = null!;
}
