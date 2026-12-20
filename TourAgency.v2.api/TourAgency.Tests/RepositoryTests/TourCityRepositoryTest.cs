using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TourCityRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var tourCity = CreateValidTourCity();

        UnitOfWork.TourCityRepository.Insert(tourCity);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<TourCity>().Find(tourCity.TourCityId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tourCity = UnitOfWork.TourCityRepository.GetById(1);
        var days = tourCity.Days + 1;

        tourCity.Days = days;

        UnitOfWork.TourCityRepository.Update(tourCity);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<TourCity>().Find(1)!.Days, Is.EqualTo(days));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.TourCityRepository.Delete(1);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<TourCity>().Find(1), Is.Null);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void GetById_ShouldReturnTourCityById(int id)
    {
        var tourCity = UnitOfWork.TourCityRepository.GetById(id);

        Assert.That(tourCity.TourCityId, Is.EqualTo(id));
    }

    [Test]
    public void GetAll_ShouldReturnSeededTourCities()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<TourCity>().Count();
        var tourCities = UnitOfWork.TourCityRepository.GetAll().ToList();

        Assert.That(tourCities, Has.Count.EqualTo(count));
    }

    [TestCase(nameof(TourCity.TourId))]
    [TestCase(nameof(TourCity.CityId))]
    [TestCase(nameof(TourCity.HotelId))]
    public void InsertTest_ShouldNotInsertInvalidForeignKey(string property)
    {
        var tourCity = CreateValidTourCity();

        switch (property)
        {
            case nameof(TourCity.TourId):
                tourCity.TourId = -1;
                break;

            case nameof(TourCity.CityId):
                tourCity.CityId = -1;
                break;

            case nameof(TourCity.HotelId):
                tourCity.HotelId = -1;
                break;
        }

        UnitOfWork.TourCityRepository.Insert(tourCity);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    // Todo: Add checks to fluent api.
    //[TestCase(0)]
    //[TestCase(-1)]
    //public void InsertTest_ShouldNotInsertInvalidDays(int days)
    //{
    //    var tourCity = CreateValidTourCity();
    //    tourCity.Days = days;

    //    UnitOfWork.TourCityRepository.Insert(tourCity);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[TestCase(0)]
    //[TestCase(-1)]
    //public void UpdateTest_ShouldNotUpdateInvalidDays(int days)
    //{
    //    var tourCity = UnitOfWork.TourCityRepository.GetById(1);
    //    tourCity.Days = days;

    //    UnitOfWork.TourCityRepository.Update(tourCity);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[TestCase(0)]
    //[TestCase(-1)]
    //public void InsertTest_ShouldNotInsertInvalidVisitOrder(int visitOrder)
    //{
    //    var tourCity = CreateValidTourCity();
    //    tourCity.VisitOrder = visitOrder;

    //    UnitOfWork.TourCityRepository.Insert(tourCity);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[TestCase(0)]
    //[TestCase(-1)]
    //public void UpdateTest_ShouldNotUpdateInvalidVisitOrder(int visitOrder)
    //{
    //    var tourCity = UnitOfWork.TourCityRepository.GetById(1);
    //    tourCity.VisitOrder = visitOrder;

    //    UnitOfWork.TourCityRepository.Update(tourCity);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    [Test]
    public void InsertTest_ShouldNotInsertDuplicateVisitOrder()
    {
        using var ctx = CreateContext();

        var tourCity = CreateValidTourCity();

        tourCity.VisitOrder = ctx.Set<TourCity>()
            .First(tc => tc.TourId == tourCity.TourId)
            .VisitOrder;

        UnitOfWork.TourCityRepository.Insert(tourCity);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingTourCity()
    {
        var tourCity = CreateValidTourCity();
        tourCity.TourCityId = -2;

        UnitOfWork.TourCityRepository.Update(tourCity);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingTourCity()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourCityRepository.Delete(-1));
    }

    private static TourCity CreateValidTourCity()
    {
        using var ctx = CreateContext();

        const int tourId = 1;

        var hotel = ctx.Set<Hotel>()
            .First(h => !ctx.Set<TourCity>()
                .Any(tc => tc.TourId == tourId && tc.CityId == h.CityId));

        var visitOrder = ctx.Set<TourCity>()
            .Where(tc => tc.TourId == tourId)
            .Max(tc => (int?)tc.VisitOrder) ?? 0;

        return new TourCity
        {
            TourId = tourId,
            CityId = hotel.CityId,
            HotelId = hotel.HotelId,
            Days = 3,
            VisitOrder = visitOrder + 1
        };
    }
}