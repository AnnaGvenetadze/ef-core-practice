using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.UOF;

namespace TourAgency.Repositories.Registrations;

public static class RepositoryRegistration
{
    public static IServiceCollection AddRepositories(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<TourAgencyDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork>(provider =>
            UnitOfWorkFactory.Create(provider.GetRequiredService<TourAgencyDbContext>()));
        
        return services;
    }
}

/*
     DI Container UnitOfWork-ის მოთხოვნისას გამოიძახებს ჩვენს Factory-ს,
     მიაწვდის შესაბამის DbContext-ს და დაბრუნებულ ობიექტს შეინახავს
     მიმდინარე Scope-ში. თუ  TourAgencyDbContext უკვე შექმნილია, აბრუნებს არსებულ ობიექტს.
     თუ ჯერ არ არის შექმნილი, ქმნის ახალს.
*/