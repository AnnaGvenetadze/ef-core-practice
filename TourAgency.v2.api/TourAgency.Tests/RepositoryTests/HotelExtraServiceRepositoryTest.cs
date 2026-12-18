using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class HotelExtraServiceRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var hotelExtraService = new HotelExtraService { HotelId = 2, ExtraServiceId = 1, Price = 30.00m, IsAvailable = true };

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.HotelExtraServiceRepository.Insert(hotelExtraService);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var saved = ctx.Set<HotelExtraService>().Find(hotelExtraService.HotelExtraServiceId)!;
        Assert.That(saved.Price, Is.EqualTo(30.00m));
        Assert.That(saved.HotelId, Is.EqualTo(2));
        Assert.That(saved.ExtraServiceId, Is.EqualTo(1));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var hotelExtraService = UnitOfWork.HotelExtraServiceRepository.GetById(1);
        hotelExtraService.Price = 99.00m;
        hotelExtraService.IsAvailable = false;

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.HotelExtraServiceRepository.Update(hotelExtraService);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var saved = ctx.Set<HotelExtraService>().Find(1)!;
        Assert.That(saved.Price, Is.EqualTo(99.00m));
        Assert.That(saved.IsAvailable, Is.False);
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.HotelExtraServiceRepository.Delete(6);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<HotelExtraService>().Find(6), Is.Null);
        Assert.That(ctx.Set<HotelExtraService>().Count(), Is.EqualTo(5));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var hotelExtraService = UnitOfWork.HotelExtraServiceRepository.GetById(2);
        using var ctx = CreateContext();

        var saved = ctx.Set<HotelExtraService>().Find(2)!;
        Assert.That(saved.Price, Is.EqualTo(hotelExtraService.Price));
        Assert.That(saved.HotelId, Is.EqualTo(1));
        Assert.That(saved.ExtraServiceId, Is.EqualTo(2));
    }

    [Test]
    public void GetAll_ReturnsSeededHotelExtraServices()
    {
        var all = UnitOfWork.HotelExtraServiceRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(6));
    }

    [Test]
    public void InsertTest_NonExistingHotel_ShouldThrowDbUpdateException()
    {
        var hotelExtraService = new HotelExtraService { HotelId = -1, ExtraServiceId = 1, Price = 30.00m };

        UnitOfWork.HotelExtraServiceRepository.Insert(hotelExtraService);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var hotelExtraService = new HotelExtraService { HotelExtraServiceId = -2, HotelId = 1, ExtraServiceId = 1, Price = 10.00m };

        UnitOfWork.HotelExtraServiceRepository.Update(hotelExtraService);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.HotelExtraServiceRepository.Delete(-1));
    }
}
