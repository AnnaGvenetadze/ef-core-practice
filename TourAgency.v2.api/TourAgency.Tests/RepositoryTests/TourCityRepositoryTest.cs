using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TourCityRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var tourCity = new TourCity { TourId = 4, CityId = 5, HotelId = 7, Days = 1 };
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TourCityRepository.Insert(tourCity);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<TourCity>().Find(tourCity.TourCityId)!.Days, Is.EqualTo(1));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tourCity = UnitOfWork.TourCityRepository.GetById(1);
        tourCity.Days = 10;

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TourCityRepository.Update(tourCity);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }
        
        using var ctx = CreateContext();
        Assert.That(ctx.Set<TourCity>().Find(1)!.Days, Is.EqualTo(tourCity.Days));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TourCityRepository.Delete(5);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<TourCity>().Find(5), Is.Null);
        Assert.That(ctx.Set<TourCity>().Count(), Is.EqualTo(4));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var tourCity = UnitOfWork.TourCityRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<TourCity>().Find(2)!.Days, Is.EqualTo(tourCity.Days));
    }

    [Test]
    public void GetAll_ReturnsSeededTourCities()
    {
        var all = UnitOfWork.TourCityRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(5));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var tourCity = new TourCity { TourId = 4, CityId = 5, HotelId = 999, Days = 1 };

        UnitOfWork.TourCityRepository.Insert(tourCity);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var tourCity = new TourCity { TourCityId = -2, TourId = 1, CityId = 1, HotelId = 1, Days = 3 };

        UnitOfWork.TourCityRepository.Update(tourCity);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.TourCityRepository.Delete(-1));
    }
}
