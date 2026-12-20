using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class HotelExtraServiceRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        using var ctx = CreateContext();

        var hotelId = ctx.Set<Hotel>()
            .Select(h => h.HotelId)
            .First();

        var service = new ExtraService
        {
            ServiceName = "TestService",
            CreateDate = DateTime.UtcNow
        };

        ctx.Set<ExtraService>().Add(service);
        ctx.SaveChanges();

        var hotelService = new HotelExtraService
        {
            HotelId = hotelId,
            ExtraServiceId = service.ExtraServiceId,
            Price = 50,
            IsAvailable = true
        };

        UnitOfWork.HotelExtraServiceRepository.Insert(hotelService);
        UnitOfWork.SaveChanges();

        Assert.That(
            ctx.Set<HotelExtraService>().Find(hotelService.HotelExtraServiceId),
            Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        using var ctx = CreateContext();

        var id = ctx.Set<HotelExtraService>()
            .Select(s => s.HotelExtraServiceId)
            .First();

        var hotelService = UnitOfWork.HotelExtraServiceRepository.GetById(id);
        hotelService.Price = 100;
        hotelService.IsAvailable = false;

        UnitOfWork.HotelExtraServiceRepository.Update(hotelService);
        UnitOfWork.SaveChanges();

        var updatedService = ctx.Set<HotelExtraService>().Find(id)!;

        Assert.That(updatedService.Price, Is.EqualTo(100));
        Assert.That(updatedService.IsAvailable, Is.False);
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        using var ctx = CreateContext();

        var id = ctx.Set<HotelExtraService>()
            .Select(s => s.HotelExtraServiceId)
            .First();

        UnitOfWork.HotelExtraServiceRepository.Delete(id);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<HotelExtraService>().Find(id), Is.Null);
    }

    [Test]
    public void GetById_ShouldReturnHotelServiceById()
    {
        using var ctx = CreateContext();

        var id = ctx.Set<HotelExtraService>()
            .Select(s => s.HotelExtraServiceId)
            .First();

        var hotelService = UnitOfWork.HotelExtraServiceRepository.GetById(id);

        Assert.That(hotelService.HotelExtraServiceId, Is.EqualTo(id));
    }

    [Test]
    public void GetAll_ShouldReturnSeededHotelServices()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<HotelExtraService>().Count();
        var hotelServices = UnitOfWork.HotelExtraServiceRepository.GetAll().ToList();

        Assert.That(hotelServices, Has.Count.EqualTo(count));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidHotelId()
    {
        using var ctx = CreateContext();

        var serviceId = ctx.Set<ExtraService>()
            .Select(s => s.ExtraServiceId)
            .First();

        var hotelService = new HotelExtraService
        {
            HotelId = -1,
            ExtraServiceId = serviceId,
            Price = 50
        };

        UnitOfWork.HotelExtraServiceRepository.Insert(hotelService);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidExtraServiceId()
    {
        using var ctx = CreateContext();

        var hotelId = ctx.Set<Hotel>()
            .Select(h => h.HotelId)
            .First();

        var hotelService = new HotelExtraService
        {
            HotelId = hotelId,
            ExtraServiceId = -1,
            Price = 50
        };

        UnitOfWork.HotelExtraServiceRepository.Insert(hotelService);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingHotelService()
    {
        using var ctx = CreateContext();

        var hotelId = ctx.Set<Hotel>()
            .Select(h => h.HotelId)
            .First();

        var serviceId = ctx.Set<ExtraService>()
            .Select(s => s.ExtraServiceId)
            .First();

        var hotelService = new HotelExtraService
        {
            HotelExtraServiceId = -2,
            HotelId = hotelId,
            ExtraServiceId = serviceId,
            Price = 50
        };

        UnitOfWork.HotelExtraServiceRepository.Update(hotelService);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingHotelService()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelExtraServiceRepository.Delete(-1));
    }

    [Test]
    public void InsertTest_ShouldNotInsertDuplicateHotelService()
    {
        using var ctx = CreateContext();

        var existingService = ctx.Set<HotelExtraService>().First();

        var hotelService = new HotelExtraService
        {
            HotelId = existingService.HotelId,
            ExtraServiceId = existingService.ExtraServiceId,
            Price = 50
        };

        UnitOfWork.HotelExtraServiceRepository.Insert(hotelService);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }
    //// Todo: add check in fluent api
    //[Test]
    //public void UpdateTest_ShouldNotUpdateNegativePrice()
    //{
    //    using var ctx = CreateContext();

    //    var id = ctx.Set<HotelExtraService>()
    //        .Select(s => s.HotelExtraServiceId)
    //        .First();

    //    var hotelService = UnitOfWork.HotelExtraServiceRepository.GetById(id);
    //    hotelService.Price = -50;

    //    UnitOfWork.HotelExtraServiceRepository.Update(hotelService);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}
}