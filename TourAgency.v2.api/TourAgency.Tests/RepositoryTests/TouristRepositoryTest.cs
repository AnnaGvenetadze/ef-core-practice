using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TouristRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var tourist = new Tourist { FirstName = "test", LastName = "test", PersonalNumber = "11111111111", BirthDate = new DateTime(1990, 5, 14), Phone = "+925255143456" };

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TouristRepository.Insert(tourist);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tourist>().Find(tourist.TouristId)!.FirstName, Is.EqualTo("test"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tourist = UnitOfWork.TouristRepository.GetById(1);
        tourist.FirstName = "Test3";

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TouristRepository.Update(tourist);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Tourist>().Find(1)!.FirstName, Is.EqualTo(tourist.FirstName));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TouristRepository.Delete(4);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var tourist = ctx.Set<Tourist>().Find(4);
        Assert.That(tourist!.IsActive, Is.False);
        Assert.That(ctx.Set<Tourist>().Count(), Is.EqualTo(4));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var tourist = UnitOfWork.TouristRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<Tourist>().Find(2)!.FirstName, Is.EqualTo(tourist.FirstName));
    }

    [Test]
    public void GetAll_ReturnsSeededCountries()
    {
        var all = UnitOfWork.TouristRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(4));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var ahmet = new Tourist { FirstName = null!, LastName = "Yilmaz", PersonalNumber = "12345678901", BirthDate = new DateTime(1978, 3, 21), Phone = "+905321234567" };

        UnitOfWork.TouristRepository.Insert(ahmet);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var tourist = new Tourist { TouristId = -2, FirstName = "test" };

        UnitOfWork.TouristRepository.Update(tourist);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.TouristRepository.Delete(-1));
    }
}