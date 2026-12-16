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
        var rustaveli = new Hotel { HotelName = "Rustaveli Palace", Stars = 5, PricePerDay = 150.00m, MealsIncluded = true, ExtraServices = "Spa, Airport transfer", City = tbilisi };
        var oldTown = new Hotel { HotelName = "Old Town Hostel", Stars = 2, PricePerDay = 30.00m, MealsIncluded = false, ExtraServices = null, City = tbilisi };
        var blackSea = new Hotel { HotelName = "Black Sea Resort", Stars = 4, PricePerDay = 90.00m, MealsIncluded = true, ExtraServices = "Pool", City = batumi };
        var bosphorus = new Hotel { HotelName = "Bosphorus View", Stars = 4, PricePerDay = 110.00m, MealsIncluded = true, ExtraServices = "Breakfast terrace", City = istanbul };
        var lara = new Hotel { HotelName = "Lara Beach Hotel", Stars = 5, PricePerDay = 180.00m, MealsIncluded = true, ExtraServices = "All inclusive, Private beach", City = antalya };
        var colosseum = new Hotel { HotelName = "Colosseum Inn", Stars = 3, PricePerDay = 85.50m, MealsIncluded = false, ExtraServices = null, City = rome };
        var romaBudget = new Hotel { HotelName = "Roma Budget Stay", Stars = 2, PricePerDay = 45.00m, MealsIncluded = false, ExtraServices = null, City = rome };

        // ---- Tours -------------------------------------------------------------------
        // TourCode is CHAR(5): always exactly 5 characters, otherwise SQL Server pads it with spaces.
        // TotalPrice here = sum(TourCity.Days * Hotel.PricePerDay) and DurationDays = sum(TourCity.Days).
        var georgiaClassic = new Tour { TourName = "Georgia Classic", TourCode = "GEO01", DurationDays = 5, TotalPrice = 630.00m }; // 3*150 + 2*90
        var turkeyHigh = new Tour { TourName = "Turkey Highlights", TourCode = "TUR01", DurationDays = 7, TotalPrice = 1050.00m }; // 3*110 + 4*180
        var romeWeekend = new Tour { TourName = "Rome Weekend", TourCode = "ROM01", DurationDays = 3, TotalPrice = 256.50m }; // 3*85.50
        var draft = new Tour { TourName = "Draft Tour", TourCode = "DRF01", DurationDays = 1, TotalPrice = 0m };

        // ---- TourCities (unique per Tour+City) ----------------------------------------
        var tourCities = new[]
        {
            new TourCity { Tour = georgiaClassic, City = tbilisi,  Hotel = rustaveli, Days = 3 },
            new TourCity { Tour = georgiaClassic, City = batumi,   Hotel = blackSea,  Days = 2 },
            new TourCity { Tour = turkeyHigh,     City = istanbul, Hotel = bosphorus, Days = 3 },
            new TourCity { Tour = turkeyHigh,     City = antalya,  Hotel = lara,      Days = 4 },
            new TourCity { Tour = romeWeekend,    City = rome,     Hotel = colosseum, Days = 3 },
        };

        // ---- Tourists ----------------------------------------------------------------
        // PersonalNumber is CHAR(11) unique: exactly 11 characters. These are fake numbers.
        var giorgi = new Tourist { FirstName = "Giorgi", LastName = "Beridze", PersonalNumber = "01001011111", BirthDate = new DateTime(1990, 5, 14), Phone = "+995555123456" };
        var nino = new Tourist { FirstName = "Nino", LastName = "Kapanadze", PersonalNumber = "01001022222", BirthDate = new DateTime(1985, 11, 2), Phone = "+995599654321" };
        var ahmet = new Tourist { FirstName = "Ahmet", LastName = "Yilmaz", PersonalNumber = "12345678901", BirthDate = new DateTime(1978, 3, 21), Phone = "+905321234567" };
        var maria = new Tourist { FirstName = "Maria", LastName = "Rossi", PersonalNumber = "98765432109", BirthDate = new DateTime(1995, 7, 30), Phone = "+393331234567" };

        // ---- Bookings (TouristTour); arrival = departure + tour duration ---------------
        var georgiaDeparture = new DateTime(2026, 6, 1);
        var turkeyDeparture = new DateTime(2026, 9, 10);
        var romeDeparture = new DateTime(2026, 7, 4);

        var bookings = new[]
        {
            new TouristTour { Tourist = giorgi, Tour = georgiaClassic, DepartureDate = georgiaDeparture, ArrivalDate = georgiaDeparture.AddDays(georgiaClassic.DurationDays) },
            new TouristTour { Tourist = nino,   Tour = georgiaClassic, DepartureDate = georgiaDeparture, ArrivalDate = georgiaDeparture.AddDays(georgiaClassic.DurationDays) },
            new TouristTour { Tourist = giorgi, Tour = turkeyHigh,     DepartureDate = turkeyDeparture,  ArrivalDate = turkeyDeparture.AddDays(turkeyHigh.DurationDays) },
            new TouristTour { Tourist = nino,   Tour = turkeyHigh,     DepartureDate = turkeyDeparture,  ArrivalDate = turkeyDeparture.AddDays(turkeyHigh.DurationDays) },
            new TouristTour { Tourist = ahmet,  Tour = romeWeekend,    DepartureDate = romeDeparture,    ArrivalDate = romeDeparture.AddDays(romeWeekend.DurationDays) },
        };

        var countries = new[] { georgia, turkey, italy, iceland };
        var cities = new[] { tbilisi, batumi, istanbul, antalya, rome, florence };
        var hotels = new[] { rustaveli, oldTown, blackSea, bosphorus, lara, colosseum, romaBudget };
        var tours = new[] { georgiaClassic, turkeyHigh, romeWeekend, draft };
        var tourists = new[] { giorgi, nino, ahmet, maria };

        ctx.Set<Country>().AddRange(countries);
        ctx.Set<City>().AddRange(cities);
        ctx.Set<Hotel>().AddRange(hotels);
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
            Tours = tours,
            TourCities = tourCities,
            Tourists = tourists,
            TouristTours = bookings,
        };
    }
}
