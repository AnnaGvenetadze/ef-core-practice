using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TourRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        using var ctx = CreateContext();

        var usedCodes = ctx.Set<Tour>()
            .Select(t => t.TourCode)
            .ToHashSet();

        var tourCode = Enumerable.Range(10000, 90000)
            .Select(n => n.ToString())
            .First(code => !usedCodes.Contains(code));

        var tour = new Tour
        {
            TourName = "TestTour",
            TourCode = tourCode,
            TotalPrice = 1000,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today.AddDays(17),
            MaxParticipants = 20
        };

        UnitOfWork.TourRepository.Insert(tour);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<Tour>().Find(tour.TourId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var tour = UnitOfWork.TourRepository.GetById(1);
        var price = tour.TotalPrice + 100;

        tour.TotalPrice = price;

        UnitOfWork.TourRepository.Update(tour);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Tour>().Find(1)!.TotalPrice, Is.EqualTo(price));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Tour>().Count();

        UnitOfWork.TourRepository.Delete(1);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<Tour>().Find(1)!.IsActive, Is.False);
        Assert.That(ctx.Set<Tour>().Count(), Is.EqualTo(count));
    }

    [TestCase(1)]
    [TestCase(2)]
    public void GetById_ShouldReturnTourById(int id)
    {
        var tour = UnitOfWork.TourRepository.GetById(id);

        Assert.That(tour.TourId, Is.EqualTo(id));
    }

    [Test]
    public void GetAll_ShouldReturnSeededTours()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Tour>().Count();
        var tours = UnitOfWork.TourRepository.GetAll().ToList();

        Assert.That(tours, Has.Count.EqualTo(count));
    }
    //// Todo: add checks in fluent
    //[TestCase("1234")]
    //[TestCase("123456")]
    //[TestCase("1234A")]
    //public void UpdateTest_ShouldNotUpdateInvalidTourCode(string tourCode)
    //{
    //    var tour = UnitOfWork.TourRepository.GetById(1);
    //    tour.TourCode = tourCode;

    //    UnitOfWork.TourRepository.Update(tour);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    [Test]
    public void InsertTest_ShouldNotInsertDuplicateTourCode()
    {
        using var ctx = CreateContext();

        var tourCode = ctx.Set<Tour>().Find(1)!.TourCode;

        var tour = new Tour
        {
            TourName = "TestTour",
            TourCode = tourCode,
            TotalPrice = 1000,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today.AddDays(17),
            MaxParticipants = 20
        };

        UnitOfWork.TourRepository.Insert(tour);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }
   
    //[Test]
    //public void UpdateTest_ShouldNotUpdateNegativePrice()
    //{
    //    var tour = UnitOfWork.TourRepository.GetById(1);
    //    tour.TotalPrice = -100;

    //    UnitOfWork.TourRepository.Update(tour);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[TestCase(0)]
    //[TestCase(-1)]
    //public void UpdateTest_ShouldNotUpdateInvalidMaxParticipants(int maxParticipants)
    //{
    //    var tour = UnitOfWork.TourRepository.GetById(1);
    //    tour.MaxParticipants = maxParticipants;

    //    UnitOfWork.TourRepository.Update(tour);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    //[Test]
    //public void UpdateTest_ShouldNotUpdateInvalidEndDate()
    //{
    //    var tour = UnitOfWork.TourRepository.GetById(1);
    //    tour.EndDate = tour.StartDate.AddDays(-1);

    //    UnitOfWork.TourRepository.Update(tour);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingTour()
    {
        var tour = new Tour
        {
            TourId = -2,
            TourName = "TestTour",
            TourCode = "99999",
            TotalPrice = 1000,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today.AddDays(17),
            MaxParticipants = 20
        };

        UnitOfWork.TourRepository.Update(tour);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingTour()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourRepository.Delete(-1));
    }
}