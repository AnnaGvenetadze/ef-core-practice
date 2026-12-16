using TourAgency.Entities;

namespace TourAgency.Tests.Infrastructure;

/// <summary>
/// EF equivalent of sp_SeedDatabase. One SaveChanges = one transaction, so a seed either fully
/// succeeds or leaves nothing behind. EF orders the INSERTs by FK dependency, so no manual
/// "1. Suppliers, 2. Categories..." ordering and no hand-maintained "-- Id = 3" comments.
/// Data is fully deterministic (no DateTime.Now) so assertions never flake.
/// </summary>


/// <summary>
/// Handles to everything the seeder inserted. Ids are filled in by EF after SaveChanges,
/// so tests should use e.g. Seed.Georgia.CountryId instead of hard-coding "1".
/// NOTE: these are detached POCOs. Don't pass them straight to repository.Update() - with
/// navigation properties populated, DbSet.Update() would mark the whole graph as Modified.
/// </summary>
/// 
public sealed class SeedData
{
    // Countries
    public Country Georgia { get; init; } = null!;
    public Country Turkey { get; init; } = null!;
    public Country Italy { get; init; } = null!;
    public Country Iceland { get; init; } = null!;          // no cities  -> safe to delete

    // Cities
    public City Tbilisi { get; init; } = null!;
    public City Batumi { get; init; } = null!;
    public City Istanbul { get; init; } = null!;
    public City Antalya { get; init; } = null!;
    public City Rome { get; init; } = null!;
    public City Florence { get; init; } = null!;           // no hotels, no tours -> safe to delete

    // Hotels
    public Hotel RustaveliPalace { get; init; } = null!;   // Tbilisi, 5*, meals, extra services
    public Hotel OldTownHostel { get; init; } = null!;     // Tbilisi, 2*, no meals, ExtraServices = null, not in any tour
    public Hotel BlackSeaResort { get; init; } = null!;    // Batumi
    public Hotel BosphorusView { get; init; } = null!;     // Istanbul
    public Hotel LaraBeachHotel { get; init; } = null!;    // Antalya
    public Hotel ColosseumInn { get; init; } = null!;      // Rome
    public Hotel RomaBudgetStay { get; init; } = null!;    // Rome, not in any tour -> safe to delete

    // Tours
    public Tour GeorgiaClassic { get; init; } = null!;     // GEO01, 5 days, 2 cities, 2 bookings
    public Tour TurkeyHighlights { get; init; } = null!;   // TUR01, 7 days, 2 cities, 2 bookings
    public Tour RomeWeekend { get; init; } = null!;        // ROM01, 3 days, 1 city,  1 booking
    public Tour DraftTour { get; init; } = null!;          // DRF01, no cities, no tourists -> safe to delete

    // Tourists
    public Tourist GiorgiBeridze { get; init; } = null!;   // 2 bookings
    public Tourist NinoKapanadze { get; init; } = null!;   // 2 bookings
    public Tourist AhmetYilmaz { get; init; } = null!;     // 1 booking
    public Tourist MariaRossi { get; init; } = null!;      // no bookings -> safe to delete

    public IReadOnlyList<Country> Countries { get; init; } = [];
    public IReadOnlyList<City> Cities { get; init; } = [];
    public IReadOnlyList<Hotel> Hotels { get; init; } = [];
    public IReadOnlyList<Tour> Tours { get; init; } = [];
    public IReadOnlyList<TourCity> TourCities { get; init; } = [];
    public IReadOnlyList<Tourist> Tourists { get; init; } = [];
    public IReadOnlyList<TouristTour> TouristTours { get; init; } = [];
}
