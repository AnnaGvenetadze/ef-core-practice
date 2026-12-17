using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.UOF;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(TourAgencyDbContext context)
    {
        return new UnitOfWork(context);
    }
}

/* --------- სარგებლობა:
var devUow = UnitOfWorkFactory.Create(devConnectionString);
var testUow = UnitOfWorkFactory.Create(testConnectionString); 

var uow = UnitOfWorkFactory.Create(
    connectionString,
    DatabaseProvider.PostgreSql); -> დაემატება პროვაიდერიც თუ სხვადასხვა DBMS-ზე მუშაობა გვინდა
--------- */