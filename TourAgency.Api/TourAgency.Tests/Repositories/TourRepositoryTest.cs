using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TourRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var tour = new Tour { TourName = "test1", TourCode = "GEO11", DurationDays = 5, TotalPrice = 630.00m };

        UnitOfWork.TourRepository.Insert(tour);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tour>().Find(tour.TourId)!.TourName, Is.EqualTo("test1"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tour = UnitOfWork.TourRepository.GetById(3);
        tour.TourCode = "ROM05";

        UnitOfWork.TourRepository.Update(tour);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tour>().Find(3)!.TourCode, Is.EqualTo(tour.TourCode));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.TourRepository.Delete(4);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tour>().Find(4), Is.Null);
        Assert.That(ctx.Set<Tour>().Count(), Is.EqualTo(3));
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
        var tour = new Tour { TourName = null!, TourCode = "GE111", DurationDays = 5, TotalPrice = 630.00m };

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