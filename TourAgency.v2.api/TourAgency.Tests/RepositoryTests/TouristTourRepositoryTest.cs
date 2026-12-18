using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class TouristTourRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var booking = new TouristTour { TouristId = 4, TourId = 4, DepartureDate = new DateTime(2026, 10, 1), ArrivalDate = new DateTime(2026, 10, 2) };

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TouristTourRepository.Insert(booking);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<TouristTour>().Find(booking.TripId)!.DepartureDate, Is.EqualTo(new DateTime(2026, 10, 1)));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var booking = UnitOfWork.TouristTourRepository.GetById(1);
        booking.DepartureDate = new DateTime(2026, 12, 1);
        booking.ArrivalDate = new DateTime(2026, 12, 6);

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TouristTourRepository.Update(booking);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<TouristTour>().Find(1)!.DepartureDate, Is.EqualTo(booking.DepartureDate));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.TouristTourRepository.Delete(5);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<TouristTour>().Find(5), Is.Null);
        Assert.That(ctx.Set<TouristTour>().Count(), Is.EqualTo(4));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var booking = UnitOfWork.TouristTourRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<TouristTour>().Find(2)!.TouristId, Is.EqualTo(booking.TouristId));
    }

    [Test]
    public void GetAll_ReturnsSeededTouristTours()
    {
        var all = UnitOfWork.TouristTourRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(5));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var booking = new TouristTour
        {
            TouristId = 999,
            TourId = 4,
            DepartureDate = new DateTime(2026, 10, 1),
            ArrivalDate = new DateTime(2026, 10, 2)
        };

        UnitOfWork.TouristTourRepository.Insert(booking);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var booking = new TouristTour
        {
            TripId = -2,
            TouristId = 1,
            TourId = 1,
            DepartureDate = new DateTime(2026, 10, 1),
            ArrivalDate = new DateTime(2026, 10, 2)
        };

        UnitOfWork.TouristTourRepository.Update(booking);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.TouristTourRepository.Delete(-1));
    }
}