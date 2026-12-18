using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class CityRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var city = new City { CityName = "Test5" , CountryId = 3};

        UnitOfWork.BeginTransaction();
        try
        {
            
            UnitOfWork.CityRepository.Insert(city);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<City>().Find(city.CityId)!.CityName, Is.EqualTo("Test5"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var city = UnitOfWork.CityRepository.GetById(1);
        city.CityName = "Test3";

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.CityRepository.Update(city);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<City>().Find(1)!.CityName, Is.EqualTo(city.CityName));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.CityRepository.Delete(6);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var city = ctx.Set<City>().Find(6)!;
        Assert.That(city.IsActive, Is.False);
        Assert.That(ctx.Set<City>().Count(), Is.EqualTo(6));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var city = UnitOfWork.CityRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<City>().Find(2)!.CityName, Is.EqualTo(city.CityName));
    }

    [Test]
    public void GetAll_ReturnsSeededCountries()
    {
        var all = UnitOfWork.CityRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(6));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var city = new City { CityName = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" };

        UnitOfWork.CityRepository.Insert(city);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var city = new City { CityId = -2, CityName = "Batumi" };

        UnitOfWork.CityRepository.Update(city);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.CityRepository.Delete(-1));
    }
}