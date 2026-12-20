using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class HotelRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var hotel = new Hotel
        {
            HotelName = "TestHotel",
            Stars = 4,
            PricePerDay = 150,
            MealsIncluded = true,
            CityId = 1
        };

        UnitOfWork.HotelRepository.Insert(hotel);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Hotel>().Find(hotel.HotelId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var hotel = UnitOfWork.HotelRepository.GetById(1);
        hotel.PricePerDay = 200;

        UnitOfWork.HotelRepository.Update(hotel);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Hotel>().Find(1)!.PricePerDay, Is.EqualTo(200));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Hotel>().Count();

        UnitOfWork.HotelRepository.Delete(1);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<Hotel>().Find(1)!.IsActive, Is.False);
        Assert.That(ctx.Set<Hotel>().Count(), Is.EqualTo(count));
    }

    [Test]
    public void GetById_ShouldReturnHotelById()
    {
        var hotel = UnitOfWork.HotelRepository.GetById(2);

        Assert.That(hotel.HotelId, Is.EqualTo(2));
    }

    [Test]
    public void GetAll_ShouldReturnSeededHotels()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Hotel>().Count();
        var hotels = UnitOfWork.HotelRepository.GetAll().ToList();

        Assert.That(hotels, Has.Count.EqualTo(count));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidHotelName()
    {
        var hotel = new Hotel
        {
            HotelName = null!,
            Stars = 4,
            PricePerDay = 150,
            CityId = 1
        };

        UnitOfWork.HotelRepository.Insert(hotel);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [TestCase(-1, 1)]
    [TestCase(1, -1)]
    public void InsertTest_ShouldNotInsertInvalidForeignKey(int hotelId, int serviceId)
    {
        var hotelService = new HotelExtraService
        {
            HotelId = hotelId,
            ExtraServiceId = serviceId,
            Price = 50
        };

        UnitOfWork.HotelExtraServiceRepository.Insert(hotelService);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingHotel()
    {
        var hotel = new Hotel
        {
            HotelId = -2,
            HotelName = "TestHotel",
            Stars = 4,
            PricePerDay = 150,
            CityId = 1
        };

        UnitOfWork.HotelRepository.Update(hotel);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingHotel()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelRepository.Delete(-1));
    }
    //// Todo: add check for stars and price.
    //[TestCase(0)]
    //[TestCase(6)]
    //[TestCase(255)]
    //public void InsertTest_ShouldNotInsertInvalidStars(int stars)
    //{
    //    var hotel = new Hotel
    //    {
    //        HotelName = "TestHotel",
    //        Stars = (byte)stars,
    //        PricePerDay = 150,
    //        CityId = 1
    //    };

    //    UnitOfWork.HotelRepository.Insert(hotel);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[TestCase(-1)]
    //[TestCase(-100)]
    //public void InsertTest_ShouldNotInsertNegativePrice(int price)
    //{
    //    var hotel = new Hotel
    //    {
    //        HotelName = "TestHotel",
    //        Stars = 4,
    //        PricePerDay = price,
    //        CityId = 1
    //    };

    //    UnitOfWork.HotelRepository.Insert(hotel);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}
}