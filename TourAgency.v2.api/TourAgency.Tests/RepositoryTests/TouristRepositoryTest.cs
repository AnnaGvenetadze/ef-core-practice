using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TouristRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var tourist = new Tourist
        {
            FirstName = "TestName",
            LastName = "TestLastName",
            PersonalNumber = "99999999999",
            BirthDate = new DateTime(1995, 5, 10),
            Phone = "599000001"
        };

        UnitOfWork.TouristRepository.Insert(tourist);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Tourist>().Find(tourist.TouristId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tourist = UnitOfWork.TouristRepository.GetById(1);
        tourist.FirstName = "UpdatedName";

        UnitOfWork.TouristRepository.Update(tourist);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Tourist>().Find(1)!.FirstName,
            Is.EqualTo("UpdatedName"));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Tourist>().Count();

        UnitOfWork.TouristRepository.Delete(1);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<Tourist>().Find(1)!.IsActive, Is.False);
        Assert.That(ctx.Set<Tourist>().Count(), Is.EqualTo(count));
    }

    [TestCase(1)]
    [TestCase(2)]
    public void GetById_ShouldReturnTouristById(int id)
    {
        var tourist = UnitOfWork.TouristRepository.GetById(id);

        Assert.That(tourist.TouristId, Is.EqualTo(id));
    }

    [Test]
    public void GetAll_ShouldReturnSeededTourists()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Tourist>().Count();
        var tourists = UnitOfWork.TouristRepository.GetAll().ToList();

        Assert.That(tourists, Has.Count.EqualTo(count));
    }
    //// Todo: add checks in fluent
    //[TestCase("1234567890")]
    //[TestCase("123456789012")]
    //[TestCase("1234567890A")]
    //public void InsertTest_ShouldNotInsertInvalidPersonalNumber(string personalNumber)
    //{
    //    var tourist = new Tourist
    //    {
    //        FirstName = "TestName",
    //        LastName = "TestLastName",
    //        PersonalNumber = personalNumber,
    //        BirthDate = new DateTime(1995, 5, 10),
    //        Phone = "599000001"
    //    };

    //    UnitOfWork.TouristRepository.Insert(tourist);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    [Test]
    public void InsertTest_ShouldNotInsertDuplicatePersonalNumber()
    {
        using var ctx = CreateContext();

        var personalNumber = ctx.Set<Tourist>().Find(1)!.PersonalNumber;

        var tourist = new Tourist
        {
            FirstName = "TestName",
            LastName = "TestLastName",
            PersonalNumber = personalNumber,
            BirthDate = new DateTime(1995, 5, 10),
            Phone = "599000001"
        };

        UnitOfWork.TouristRepository.Insert(tourist);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }
    // Todo: add checks in fluent
    //[TestCase(1)]
    //[TestCase(365)]
    //public void InsertTest_ShouldNotInsertInvalidBirthDate(int days)
    //{
    //    var tourist = new Tourist
    //    {
    //        FirstName = "TestName",
    //        LastName = "TestLastName",
    //        PersonalNumber = "99999999999",
    //        BirthDate = DateTime.UtcNow.Date.AddDays(days),
    //        Phone = "599000001"
    //    };

    //    UnitOfWork.TouristRepository.Insert(tourist);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[TestCase("1234567890")]
    //[TestCase("123456789012")]
    //[TestCase("1234567890A")]
    //public void UpdateTest_ShouldNotUpdateInvalidPersonalNumber(string personalNumber)
    //{
    //    var tourist = UnitOfWork.TouristRepository.GetById(1);
    //    tourist.PersonalNumber = personalNumber;

    //    UnitOfWork.TouristRepository.Update(tourist);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingTourist()
    {
        var tourist = new Tourist
        {
            TouristId = -2,
            FirstName = "TestName",
            LastName = "TestLastName",
            PersonalNumber = "99999999999",
            BirthDate = new DateTime(1995, 5, 10),
            Phone = "599000001"
        };

        UnitOfWork.TouristRepository.Update(tourist);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingTourist()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristRepository.Delete(-1));
    }
}