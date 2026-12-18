using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TourRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var tour = new Tour { TourName = "test1", TourCode = "GEO11", TotalPrice = 630.00m };

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TourRepository.Insert(tour);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tour>().Find(tour.TourId)!.TourName, Is.EqualTo("test1"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tour = UnitOfWork.TourRepository.GetById(3);
        tour.TourCode = "ROM05";

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TourRepository.Update(tour);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }
        
        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tour>().Find(3)!.TourCode, Is.EqualTo(tour.TourCode));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TourRepository.Delete(4);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var tour = ctx.Set<Tour>().Find(4);
        Assert.That(tour!.IsActive, Is.False);
        Assert.That(ctx.Set<Tour>().Count(), Is.EqualTo(4));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var tour = UnitOfWork.TourRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<Tour>().Find(2)!.TourName, Is.EqualTo(tour.TourName));
    }

    [Test]
    public void GetAll_ReturnsSeededCountries()
    {
        var all = UnitOfWork.TourRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(4));
    }

    [Test]
    public void InsertTest_NullTourName_ShouldThrowDbUpdateException()
    {
        var tour = new Tour { TourName = null!, TourCode = "GE111", TotalPrice = 630.00m };

        UnitOfWork.TourRepository.Insert(tour);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var tour = new Tour { TourId = -2, TourName = "test" };

        UnitOfWork.TourRepository.Update(tour);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.TourRepository.Delete(-1));
    }
}