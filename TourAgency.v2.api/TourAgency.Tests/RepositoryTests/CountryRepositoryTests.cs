using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class CountryRepositoryTests : RepositoryTestsBase
{
    [Test]
    public void Insert_AfterUnitOfWorkDisposed_ShouldThrowObjectDisposedException()
    {
        // Arrange
        var country = new Country { CountryName = "Georgia" };
        var repository = UnitOfWork.CountryRepository;

        UnitOfWork.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(() =>
            repository.Insert(country));
    }

    [Test]
    public void InsertTest_ShouldInsertValidData()
    {

        var country = new Country { CountryName = "Test" };

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.CountryRepository.Insert(country);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        Assert.That(ctx.Set<Country>().Find(country.CountryId)!.CountryName, Is.EqualTo("Test"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var country = UnitOfWork.CountryRepository.GetById(1);
        country.CountryName = "Test3";

        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.CountryRepository.Update(country);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }
        
        using var ctx = CreateContext();
        Assert.That(ctx.Set<Country>().Find(1)!.CountryName, Is.EqualTo(country.CountryName));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        UnitOfWork.BeginTransaction();
        try
        {
            UnitOfWork.CountryRepository.Delete(4);
            UnitOfWork.Commit();
        }
        catch
        {
            UnitOfWork.Rollback();
            throw;
        }

        using var ctx = CreateContext();
        var all = UnitOfWork.CountryRepository.GetAll().ToList();

        var country = ctx.Set<Country>().Find(4);
        Assert.That(country!.IsActive, Is.False);
        Assert.That(all, Has.Count.EqualTo(4));
    }

    [Test]
    public void GetById_ShouldGiveById()
    {
        var country = UnitOfWork.CountryRepository.GetById(2);
        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(2)!.CountryName, Is.EqualTo(country.CountryName));
    }

    [Test]
    public void GetAll_ReturnsSeededCountries()
    {
        var all = UnitOfWork.CountryRepository.GetAll().ToList();

        Assert.That(all, Has.Count.EqualTo(4));
    }


    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var country = new Country { CountryName = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" };

        UnitOfWork.CountryRepository.Insert(country);
        Assert.Throws<DbUpdateException>(() => UnitOfWork.SaveChanges());
    }


    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var country = new Country { CountryId = -2, CountryName = "Spain" };

        UnitOfWork.CountryRepository.Update(country);
        Assert.Throws<DbUpdateConcurrencyException>(() => UnitOfWork.SaveChanges());
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        Assert.Throws<KeyNotFoundException>(() => UnitOfWork.CountryRepository.Delete(-1));
    }
}