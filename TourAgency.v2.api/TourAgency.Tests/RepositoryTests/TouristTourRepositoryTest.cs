using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TouristTourRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        using var ctx = CreateContext();

        var availablePair = (
            from tourist in ctx.Set<Tourist>()
            from tour in ctx.Set<Tour>()
            where !ctx.Set<TouristTour>().Any(tt =>
                tt.TouristId == tourist.TouristId &&
                tt.TourId == tour.TourId)
            select new
            {
                tourist.TouristId,
                tour.TourId
            }).First();

        var touristTour = new TouristTour
        {
            TouristId = availablePair.TouristId,
            TourId = availablePair.TourId,
            DepartureDate = DateTime.Today.AddDays(10),
            ArrivalDate = DateTime.Today.AddDays(17)
        };

        UnitOfWork.TouristTourRepository.Insert(touristTour);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<TouristTour>().Find(touristTour.TripId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var touristTour = UnitOfWork.TouristTourRepository.GetById(1);
        var arrivalDate = touristTour.ArrivalDate.AddDays(1);

        touristTour.ArrivalDate = arrivalDate;

        UnitOfWork.TouristTourRepository.Update(touristTour);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<TouristTour>().Find(1)!.ArrivalDate,
            Is.EqualTo(arrivalDate));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.TouristTourRepository.Delete(1);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<TouristTour>().Find(1), Is.Null);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void GetById_ShouldReturnTouristTourById(int id)
    {
        var touristTour = UnitOfWork.TouristTourRepository.GetById(id);

        Assert.That(touristTour.TripId, Is.EqualTo(id));
    }

    [Test]
    public void GetAll_ShouldReturnSeededTouristTours()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<TouristTour>().Count();
        var touristTours = UnitOfWork.TouristTourRepository.GetAll().ToList();

        Assert.That(touristTours, Has.Count.EqualTo(count));
    }

    [TestCase(-1, 1)]
    [TestCase(1, -1)]
    public void InsertTest_ShouldNotInsertInvalidForeignKey(
        int touristId, int tourId)
    {
        var touristTour = new TouristTour
        {
            TouristId = touristId,
            TourId = tourId,
            DepartureDate = DateTime.Today.AddDays(10),
            ArrivalDate = DateTime.Today.AddDays(17)
        };

        UnitOfWork.TouristTourRepository.Insert(touristTour);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    //[TestCase(-1)]
    //[TestCase(-7)]
    //public void UpdateTest_ShouldNotUpdateInvalidArrivalDate(int days)
    //{
    //    var touristTour = UnitOfWork.TouristTourRepository.GetById(1);

    //    touristTour.ArrivalDate = touristTour.DepartureDate.AddDays(days);

    //    UnitOfWork.TouristTourRepository.Update(touristTour);

    //    Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    //}

    [Test]
    public void InsertTest_ShouldNotInsertDuplicateTouristTour()
    {
        using var ctx = CreateContext();

        var existing = ctx.Set<TouristTour>().Find(1)!;

        var touristTour = new TouristTour
        {
            TouristId = existing.TouristId,
            TourId = existing.TourId,
            DepartureDate = existing.DepartureDate,
            ArrivalDate = existing.ArrivalDate
        };

        UnitOfWork.TouristTourRepository.Insert(touristTour);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingTouristTour()
    {
        var touristTour = new TouristTour
        {
            TripId = -2,
            TouristId = 1,
            TourId = 1,
            DepartureDate = DateTime.Today.AddDays(10),
            ArrivalDate = DateTime.Today.AddDays(17)
        };

        UnitOfWork.TouristTourRepository.Update(touristTour);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingTouristTour()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristTourRepository.Delete(-1));
    }
}