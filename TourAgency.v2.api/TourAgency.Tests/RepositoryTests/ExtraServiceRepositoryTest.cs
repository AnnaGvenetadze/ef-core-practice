using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class ExtraServiceRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var service = new ExtraService { ServiceName = "Test Service", Description = "Test description" };

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.ExtraServiceRepository.Insert(service);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<ExtraService>().Find(service.ExtraServiceId)!.ServiceName, Is.EqualTo("Test Service"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var service = UnitOfWork.ExtraServiceRepository.GetById(1);
        service.ServiceName = "Sauna";

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.ExtraServiceRepository.Update(service);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<ExtraService>().Find(1)!.ServiceName, Is.EqualTo("Sauna"));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.ExtraServiceRepository.Delete(7);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var service = ctx.Set<ExtraService>().Find(7);
        Assert.That(service!.IsActive, Is.False);
        Assert.That(ctx.Set<ExtraService>().Count(), Is.EqualTo(7));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var service = UnitOfWork.ExtraServiceRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<ExtraService>().Find(2)!.ServiceName, Is.EqualTo(service.ServiceName));
        Assert.That(service.ServiceName, Is.EqualTo("Airport transfer"));
    }

    [Test]
    public void GetAll_ReturnsSeededExtraServices()
    {
        var all = UnitOfWork.ExtraServiceRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(7));
    }

    [Test]
    public void InsertTest_NullServiceName_ShouldThrowDbUpdateException()
    {
        var service = new ExtraService { ServiceName = null!, Description = "Test description" };

        UnitOfWork.ExtraServiceRepository.Insert(service);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var service = new ExtraService { ExtraServiceId = -2, ServiceName = "test" };

        UnitOfWork.ExtraServiceRepository.Update(service);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.ExtraServiceRepository.Delete(-1));
    }
}
