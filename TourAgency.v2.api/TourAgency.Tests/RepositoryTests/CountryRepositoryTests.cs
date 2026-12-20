using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class CountryRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var country = new Country { CountryName = "TestCountry" };

        UnitOfWork.CountryRepository.Insert(country);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Not.Null);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var country = UnitOfWork.CountryRepository.GetById(1);
        country.CountryName = "UpdatedCountry";

        UnitOfWork.CountryRepository.Update(country);
        UnitOfWork.SaveChanges();

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(1)!.CountryName,
            Is.EqualTo("UpdatedCountry"));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Country>().Count();

        UnitOfWork.CountryRepository.Delete(1);
        UnitOfWork.SaveChanges();

        Assert.That(ctx.Set<Country>().Find(1)!.IsActive, Is.False);
        Assert.That(ctx.Set<Country>().Count(), Is.EqualTo(count));
    }

    [Test]
    public void GetById_ShouldReturnCountryById()
    {
        var country = UnitOfWork.CountryRepository.GetById(2);

        Assert.That(country.CountryId, Is.EqualTo(2));
    }

    [Test]
    public void GetAll_ShouldReturnSeededCountries()
    {
        using var ctx = CreateContext();

        var count = ctx.Set<Country>().Count();
        var countries = UnitOfWork.CountryRepository.GetAll().ToList();

        Assert.That(countries, Has.Count.EqualTo(count));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var country = new Country { CountryName = null! };

        UnitOfWork.CountryRepository.Insert(country);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateNonExistingCountry()
    {
        var country = new Country
        {
            CountryId = -2,
            CountryName = "TestCountry"
        };

        UnitOfWork.CountryRepository.Update(country);

        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteNonExistingCountry()
    {
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CountryRepository.Delete(-1));
    }

    [Test]
    public void InsertTest_ShouldNotInsertDuplicateCountry()
    {
        using var ctx = CreateContext();

        var countryName = ctx.Set<Country>().Find(1)!.CountryName;

        var country = new Country { CountryName = countryName };

        UnitOfWork.CountryRepository.Insert(country);

        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }
}