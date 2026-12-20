using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class CityRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var city = new City { CityName = "Test5", CountryId = 3 };

        UnitOfWork.CityRepository.Insert(city);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<City>().Find(city.CityId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var city = UnitOfWork.CityRepository.GetById(1);
        city.CityName = "Test3";

        UnitOfWork.CityRepository.Update(city);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<City>().Find(1)!.CityName, Is.EqualTo("Test3"));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.CityRepository.Delete(6);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<City>().Find(6)!.IsActive, Is.False);
        Assert.That(ctx.Set<City>().Count(), Is.EqualTo(6));
    }

    [Test]
    public void GetById_ShouldReturnCityById()
    {
        var city = UnitOfWork.CityRepository.GetById(2);

        Assert.That(city.CityId, Is.EqualTo(2));
    }

    [Test]
    public void GetAll_ShouldReturnSeededCities()
    {
        var cities = UnitOfWork.CityRepository.GetAll().ToList();

        Assert.That(cities, Has.Count.EqualTo(6));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var city = new City
        {
            CityName = new string('a', 101),
            CountryId = 3
        };

        UnitOfWork.CityRepository.Insert(city);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingCity()
    {
        var city = new City { CityId = -2, CityName = "Batumi", CountryId = 3 };

        UnitOfWork.CityRepository.Update(city);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingCity()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.CityRepository.Delete(-1));
    }
}