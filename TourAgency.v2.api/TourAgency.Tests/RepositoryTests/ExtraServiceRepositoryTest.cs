using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class ExtraServiceRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var service = new ExtraService
        {
            ServiceName = "TestService",
            Description = "TestDescription",
            CreateDate = DateTime.UtcNow
        };

        UnitOfWork.ExtraServiceRepository.Insert(service);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<ExtraService>().Find(service.ExtraServiceId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        using var ctx = CreateContext();

        var id = ctx.Set<ExtraService>()
            .Select(s => s.ExtraServiceId)
            .First();

        var service = UnitOfWork.ExtraServiceRepository.GetById(id);
        service.ServiceName = "UpdatedService";

        UnitOfWork.ExtraServiceRepository.Update(service);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<ExtraService>().Find(id)!.ServiceName,
            Is.EqualTo("UpdatedService"));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        using var ctx = CreateContext();

        var id = ctx.Set<ExtraService>()
            .Select(s => s.ExtraServiceId)
            .First();

        var count = ctx.Set<ExtraService>().Count();

        UnitOfWork.ExtraServiceRepository.Delete(id);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<ExtraService>().Find(id)!.IsActive, Is.False);
        Assert.That(ctx.Set<ExtraService>().Count(), Is.EqualTo(count));
    }

    [Test]
    public void GetById_ShouldReturnServiceById()
    {
        using var ctx = CreateContext();

        var id = ctx.Set<ExtraService>()
            .Select(s => s.ExtraServiceId)
            .First();

        var service = UnitOfWork.ExtraServiceRepository.GetById(id);

        Assert.That(service.ExtraServiceId, Is.EqualTo(id));
    }

    [Test]
    public void GetAll_ShouldReturnSeededServices()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<ExtraService>().Count();
        var services = UnitOfWork.ExtraServiceRepository.GetAll().ToList();

        Assert.That(services, Has.Count.EqualTo(count));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var service = new ExtraService
        {
            ServiceName = null!,
            CreateDate = DateTime.UtcNow
        };

        UnitOfWork.ExtraServiceRepository.Insert(service);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingService()
    {
        var service = new ExtraService
        {
            ExtraServiceId = -2,
            ServiceName = "TestService",
            CreateDate = DateTime.UtcNow
        };

        UnitOfWork.ExtraServiceRepository.Update(service);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingService()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.ExtraServiceRepository.Delete(-1));
    }
}