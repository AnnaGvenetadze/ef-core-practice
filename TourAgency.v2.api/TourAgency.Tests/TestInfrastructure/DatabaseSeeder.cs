using TourAgency.Entities;
using TourAgency.Repositories;

namespace TourAgency.Tests.Infrastructure;

public static class DatabaseSeeder
{
    public static SeedData Seed(TourAgencyDbContext ctx)
    {
        // ---- Countries ---------------------------------------------------------------
        var georgia = new Country { CountryName = "Georgia" };
        var turkey = new Country { CountryName = "Turkey" };
        var italy = new Country { CountryName = "Italy" };
        var iceland = new Country { CountryName = "Iceland" };

        // ---- Cities ------------------------------------------------------------------
        var tbilisi = new City { CityName = "Tbilisi", Country = georgia };
        var batumi = new City { CityName = "Batumi", Country = georgia };
        var istanbul = new City { CityName = "Istanbul", Country = turkey };
        var antalya = new City { CityName = "Antalya", Country = turkey };
        var rome = new City { CityName = "Rome", Country = italy };
        var florence = new City { CityName = "Florence", Country = italy };

        // ---- Hotels ------------------------------------------------------------------
        var rustaveli = new Hotel { HotelName = "Rustaveli Palace", Stars = 5, PricePerDay = 150.00m, MealsIncluded = true, City = tbilisi };
        var oldTown = new Hotel { HotelName = "Old Town Hostel", Stars = 2, PricePerDay = 30.00m, MealsIncluded = false, City = tbilisi };
        var blackSea = new Hotel { HotelName = "Black Sea Resort", Stars = 4, PricePerDay = 90.00m, MealsIncluded = true, City = batumi };
        var bosphorus = new Hotel { HotelName = "Bosphorus View", Stars = 4, PricePerDay = 110.00m, MealsIncluded = true, City = istanbul };
        var lara = new Hotel { HotelName = "Lara Beach Hotel", Stars = 5, PricePerDay = 180.00m, MealsIncluded = true, City = antalya };
        var colosseum = new Hotel { HotelName = "Colosseum Inn", Stars = 3, PricePerDay = 85.50m, MealsIncluded = false, City = rome };
        var romaBudget = new Hotel { HotelName = "Roma Budget Stay", Stars = 2, PricePerDay = 45.00m, MealsIncluded = false, City = rome };

        // ---- Extra services (ServiceName is unique) ----------------------------------
        var spa = new ExtraService { ServiceName = "Spa", Description = "Spa and wellness center" };
        var airportTransfer = new ExtraService { ServiceName = "Airport transfer", Description = "Private transfer from/to the airport" };
        var pool = new ExtraService { ServiceName = "Pool", Description = "Outdoor swimming pool" };
        var breakfastTerrace = new ExtraService { ServiceName = "Breakfast terrace", Description = "Breakfast served on the terrace" };
        var allInclusive = new ExtraService { ServiceName = "All inclusive", Description = "All meals and drinks included" };
        var privateBeach = new ExtraService { ServiceName = "Private beach", Description = "Access to the hotel's private beach" };
        var gym = new ExtraService { ServiceName = "Gym", Description = "Fitness room" };   // not linked to any hotel -> safe to delete

        // ---- HotelExtraServices (unique per Hotel+ExtraService) ----------------------
        var hotelExtraServices = new[]
        {
            new HotelExtraService { Hotel = rustaveli, ExtraService = spa,              Price = 25.00m, IsAvailable = true },
            new HotelExtraService { Hotel = rustaveli, ExtraService = airportTransfer,  Price = 40.00m, IsAvailable = true },
            new HotelExtraService { Hotel = blackSea,  ExtraService = pool,             Price = 10.00m, IsAvailable = true },
            new HotelExtraService { Hotel = bosphorus, ExtraService = breakfastTerrace, Price = 15.00m, IsAvailable = true },
            new HotelExtraService { Hotel = lara,      ExtraService = allInclusive,     Price = 60.00m, IsAvailable = true },
            new HotelExtraService { Hotel = lara,      ExtraService = privateBeach,     Price = 20.00m, IsAvailable = true },
        };

        // ---- Tours -------------------------------------------------------------------
        // TourCode is CHAR(5): always exactly 5 characters, otherwise SQL Server pads it with spaces.
        // TotalPrice here = sum(TourCity.Days * Hotel.PricePerDay).
        // EndDate = StartDate + sum(TourCity.Days).
        var georgiaClassic = new Tour { TourName = "Georgia Classic", TourCode = "GEO01", TotalPrice = 630.00m, StartDate = new DateTime(2026, 6, 1), EndDate = new DateTime(2026, 6, 6), MaxParticipants = 20 }; // 3*150 + 2*90, 5 days
        var turkeyHigh = new Tour { TourName = "Turkey Highlights", TourCode = "TUR01", TotalPrice = 1050.00m, StartDate = new DateTime(2026, 9, 10), EndDate = new DateTime(2026, 9, 17), MaxParticipants = 15 }; // 3*110 + 4*180, 7 days
        var romeWeekend = new Tour { TourName = "Rome Weekend", TourCode = "ROM01", TotalPrice = 256.50m, StartDate = new DateTime(2026, 7, 4), EndDate = new DateTime(2026, 7, 7), MaxParticipants = 10 }; // 3*85.50, 3 days
        var draft = new Tour { TourName = "Draft Tour", TourCode = "DRF01", TotalPrice = 0m, StartDate = new DateTime(2026, 12, 1), EndDate = new DateTime(2026, 12, 2), MaxParticipants = 5 };

        // ---- TourCities (unique per Tour+City and per Tour+VisitOrder) ----------------
        var tourCities = new[]
        {
            new TourCity { Tour = georgiaClassic, City = tbilisi,  Hotel = rustaveli, Days = 3, VisitOrder = 1 },
            new TourCity { Tour = georgiaClassic, City = batumi,   Hotel = blackSea,  Days = 2, VisitOrder = 2 },
            new TourCity { Tour = turkeyHigh,     City = istanbul, Hotel = bosphorus, Days = 3, VisitOrder = 1 },
            new TourCity { Tour = turkeyHigh,     City = antalya,  Hotel = lara,      Days = 4, VisitOrder = 2 },
            new TourCity { Tour = romeWeekend,    City = rome,     Hotel = colosseum, Days = 3, VisitOrder = 1 },
        };

        // ---- Tourists ----------------------------------------------------------------
        // PersonalNumber is CHAR(11) unique: exactly 11 characters. These are fake numbers.
        var giorgi = new Tourist { FirstName = "Giorgi", LastName = "Beridze", PersonalNumber = "01001011111", BirthDate = new DateTime(1990, 5, 14), Phone = "+995555123456" };
        var nino = new Tourist { FirstName = "Nino", LastName = "Kapanadze", PersonalNumber = "01001022222", BirthDate = new DateTime(1985, 11, 2), Phone = "+995599654321" };
        var ahmet = new Tourist { FirstName = "Ahmet", LastName = "Yilmaz", PersonalNumber = "12345678901", BirthDate = new DateTime(1978, 3, 21), Phone = "+905321234567" };
        var maria = new Tourist { FirstName = "Maria", LastName = "Rossi", PersonalNumber = "98765432109", BirthDate = new DateTime(1995, 7, 30), Phone = "+393331234567" };

        // ---- Bookings (TouristTour); departure/arrival = the tour's start/end date -----
        var bookings = new[]
        {
            new TouristTour { Tourist = giorgi, Tour = georgiaClassic, DepartureDate = georgiaClassic.StartDate, ArrivalDate = georgiaClassic.EndDate },
            new TouristTour { Tourist = nino,   Tour = georgiaClassic, DepartureDate = georgiaClassic.StartDate, ArrivalDate = georgiaClassic.EndDate },
            new TouristTour { Tourist = giorgi, Tour = turkeyHigh,     DepartureDate = turkeyHigh.StartDate,     ArrivalDate = turkeyHigh.EndDate },
            new TouristTour { Tourist = nino,   Tour = turkeyHigh,     DepartureDate = turkeyHigh.StartDate,     ArrivalDate = turkeyHigh.EndDate },
            new TouristTour { Tourist = ahmet,  Tour = romeWeekend,    DepartureDate = romeWeekend.StartDate,    ArrivalDate = romeWeekend.EndDate },
        };

        var countries = new[] { georgia, turkey, italy, iceland };
        var cities = new[] { tbilisi, batumi, istanbul, antalya, rome, florence };
        var hotels = new[] { rustaveli, oldTown, blackSea, bosphorus, lara, colosseum, romaBudget };
        var extraServices = new[] { spa, airportTransfer, pool, breakfastTerrace, allInclusive, privateBeach, gym };
        var tours = new[] { georgiaClassic, turkeyHigh, romeWeekend, draft };
        var tourists = new[] { giorgi, nino, ahmet, maria };

        ctx.Set<Country>().AddRange(countries);
        ctx.Set<City>().AddRange(cities);
        ctx.Set<Hotel>().AddRange(hotels);
        ctx.Set<ExtraService>().AddRange(extraServices);
        ctx.Set<HotelExtraService>().AddRange(hotelExtraServices);
        ctx.Set<Tour>().AddRange(tours);
        ctx.Set<TourCity>().AddRange(tourCities);
        ctx.Set<Tourist>().AddRange(tourists);
        ctx.Set<TouristTour>().AddRange(bookings);

        ctx.SaveChanges();   // single transaction; generates all identity values

        return new SeedData
        {
            Georgia = georgia,
            Turkey = turkey,
            Italy = italy,
            Iceland = iceland,
            Tbilisi = tbilisi,
            Batumi = batumi,
            Istanbul = istanbul,
            Antalya = antalya,
            Rome = rome,
            Florence = florence,
            RustaveliPalace = rustaveli,
            OldTownHostel = oldTown,
            BlackSeaResort = blackSea,
            BosphorusView = bosphorus,
            LaraBeachHotel = lara,
            ColosseumInn = colosseum,
            RomaBudgetStay = romaBudget,
            Spa = spa,
            AirportTransfer = airportTransfer,
            Pool = pool,
            BreakfastTerrace = breakfastTerrace,
            AllInclusive = allInclusive,
            PrivateBeach = privateBeach,
            Gym = gym,
            GeorgiaClassic = georgiaClassic,
            TurkeyHighlights = turkeyHigh,
            RomeWeekend = romeWeekend,
            DraftTour = draft,
            GiorgiBeridze = giorgi,
            NinoKapanadze = nino,
            AhmetYilmaz = ahmet,
            MariaRossi = maria,

            Countries = countries,
            Cities = cities,
            Hotels = hotels,
            ExtraServices = extraServices,
            HotelExtraServices = hotelExtraServices,
            Tours = tours,
            TourCities = tourCities,
            Tourists = tourists,
            TouristTours = bookings,
        };
    }
}