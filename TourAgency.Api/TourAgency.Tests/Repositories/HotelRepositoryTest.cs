using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class HotelRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var hotel = new Hotel { HotelName = "test", Stars = 5, PricePerDay = 150.00m, MealsIncluded = true, ExtraServices = "Spa, Airport transfer", CityId = 2  };

        UnitOfWork.HotelRepository.Insert(hotel);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Hotel>().Find(hotel.HotelId)!.HotelName, Is.EqualTo("test"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var hotel = UnitOfWork.HotelRepository.GetById(3);
        hotel.PricePerDay = 30.00m;

        UnitOfWork.HotelRepository.Update(hotel);

        UnitOfWork.SaveChanges();
        using var ctx = CreateContext();
        Assert.That(ctx.Set<Hotel>().Find(3)!.PricePerDay, Is.EqualTo(hotel.PricePerDay));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.HotelRepository.Delete(7);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();
        var all = UnitOfWork.HotelRepository.GetAll().ToList();

        UnitOfWork.SaveChanges();
        Assert.That(ctx.Set<Hotel>().Find(7), Is.Null);
        Assert.That(all, Has.Count.EqualTo(6));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var hotel = UnitOfWork.HotelRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<Hotel>().Find(2)!.HotelName, Is.EqualTo(hotel.HotelName));
    }

    [Test]
    public void GetAll_ReturnsSeededCountries()
    {
        var all = UnitOfWork.HotelRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(7));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var hotel = new Hotel { HotelName = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" };

        UnitOfWork.HotelRepository.Insert(hotel);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var hotel = new Hotel
        {
            HotelId = -2,
            HotelName = "Black Sea Resort",
            Stars = 4,
            PricePerDay = 90.00m,
            MealsIncluded = true,
            ExtraServices = "Pool",
            CityId = 2
        };

        UnitOfWork.HotelRepository.Update(hotel);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.HotelRepository.Delete(-1));
    }
}