using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories.UOF;
using TourAgency.Tests.Bases;

namespace TourAgency.Tests;

public class UnitOfWorkTests : RepositoryTestsBase
{
    [Test]
    public void CommitTest_ShouldSaveAndCommitChanges()
    {
        var country = new Country { CountryName = "CommitTest" };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();
            uow.CountryRepository.Insert(country);
            uow.Commit();
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Not.Null);
    }

    [Test]
    public void CommitTest_ShouldSaveChangesFromMultipleRepositories()
    {
        var country = new Country { CountryName = "TestCountry" };

        var city = new City
        {
            CityName = "TestCity",
            Country = country
        };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(country);
            uow.CityRepository.Insert(city);

            uow.Commit();
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Not.Null);
        Assert.That(ctx.Set<City>().Find(city.CityId), Is.Not.Null);
    }

    [Test]
    public void RollbackTest_ShouldUndoChangesFromMultipleRepositories()
    {
        var country = new Country { CountryName = "TestCountry" };

        var city = new City
        {
            CityName = "TestCity",
            Country = country
        };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(country);
            uow.CityRepository.Insert(city);

            uow.SaveChanges();

            Assert.That(country.CountryId, Is.GreaterThan(0));
            Assert.That(city.CityId, Is.GreaterThan(0));

            uow.Rollback();
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Null);
        Assert.That(ctx.Set<City>().Find(city.CityId), Is.Null);
    }

    [Test]
    public void RollbackTest_ShouldUndoPreviousChangesWhenOperationFails()
    {
        var country = new Country { CountryName = "TestCountry" };

        var city = new City
        {
            CityName = "TestCity",
            CountryId = -1
        };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(country);
            uow.SaveChanges();

            uow.CityRepository.Insert(city);

            Assert.Throws<DbUpdateException>(() => uow.SaveChanges());

            uow.Rollback();
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Null);
    }

    [Test]
    public void CommitTest_ShouldUndoChangesWhenSavingFails()
    {
        var country = new Country { CountryName = "TestCountry" };

        var city = new City
        {
            CityName = "TestCity",
            CountryId = -1
        };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(country);
            uow.SaveChanges();

            uow.CityRepository.Insert(city);

            Assert.Throws<DbUpdateException>(() => uow.Commit());
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Null);
    }

    [Test]
    public void RollbackTest_ShouldDiscardPendingChanges()
    {
        var country = new Country { CountryName = "RollbackPendingTest" };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(country);

            uow.Rollback();

            uow.SaveChanges();
        }

        using var ctx = CreateContext();

        Assert.That(
            ctx.Set<Country>().Any(c => c.CountryName == "RollbackPendingTest"),
            Is.False);
    }

    [Test]
    public void RollbackTest_ShouldAllowNewTransaction()
    {
        var firstCountry = new Country { CountryName = "FirstCountry" };
        var secondCountry = new Country { CountryName = "SecondCountry" };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(firstCountry);
            uow.SaveChanges();

            uow.Rollback();

            uow.BeginTransaction();

            uow.CountryRepository.Insert(secondCountry);

            uow.Commit();
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(firstCountry.CountryId), Is.Null);
        Assert.That(ctx.Set<Country>().Find(secondCountry.CountryId), Is.Not.Null);
    }

    [Test]
    public void CommitTest_ShouldAllowNewTransaction()
    {
        using var uow = UnitOfWorkFactory.Create(ConnectionString);

        uow.BeginTransaction();
        uow.Commit();

        Assert.DoesNotThrow(() => uow.BeginTransaction());

        uow.Rollback();
    }

    [Test]
    public void BeginTransactionTest_ShouldNotAllowSecondTransaction()
    {
        using var uow = UnitOfWorkFactory.Create(ConnectionString);

        uow.BeginTransaction();

        Assert.Throws<InvalidOperationException>(() => uow.BeginTransaction());
    }

    [Test]
    public void CommitTest_ShouldThrowWhenTransactionDoesNotExist()
    {
        using var uow = UnitOfWorkFactory.Create(ConnectionString);

        Assert.Throws<InvalidOperationException>(() => uow.Commit());
    }

    [Test]
    public void RollbackTest_ShouldNotThrowWhenTransactionDoesNotExist()
    {
        using var uow = UnitOfWorkFactory.Create(ConnectionString);

        Assert.DoesNotThrow(() => uow.Rollback());
    }

    [Test]
    public void DisposeTest_ShouldRollbackUncommittedChanges()
    {
        var country = new Country { CountryName = "DisposeTest" };

        using (var uow = UnitOfWorkFactory.Create(ConnectionString))
        {
            uow.BeginTransaction();

            uow.CountryRepository.Insert(country);
            uow.SaveChanges();
        }

        using var ctx = CreateContext();

        Assert.That(ctx.Set<Country>().Find(country.CountryId), Is.Null);
    }

    [Test]
    public void DisposeTest_ShouldNotAllowAccessToExistingRepository()
    {
        var uow = UnitOfWorkFactory.Create(ConnectionString);

        var repository = uow.CountryRepository;

        uow.Dispose();

        Assert.Throws<ObjectDisposedException>(() => repository.GetById(1));
    }

    [Test]
    public void DisposeTest_ShouldNotReturnRepository()
    {
        var uow = UnitOfWorkFactory.Create(ConnectionString);

        uow.Dispose();

        Assert.Throws<ObjectDisposedException>(() =>
        {
            _ = uow.CountryRepository;
        });
    }

    [Test]
    public void DisposeTest_ShouldNotAllowUnitOfWorkOperations()
    {
        var uow = UnitOfWorkFactory.Create(ConnectionString);

        uow.Dispose();

        Assert.Throws<ObjectDisposedException>(() => uow.SaveChanges());
        Assert.Throws<ObjectDisposedException>(() => uow.BeginTransaction());
        Assert.Throws<ObjectDisposedException>(() => uow.Commit());
        Assert.Throws<ObjectDisposedException>(() => uow.Rollback());
    }

    [Test]
    public void DisposeTest_ShouldAllowMultipleDisposeCalls()
    {
        var uow = UnitOfWorkFactory.Create(ConnectionString);

        uow.Dispose();

        Assert.DoesNotThrow(() => uow.Dispose());
    }
}