//using TourAgency.Repositories.Registrations;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddRepositories(
//    builder.Configuration.GetConnectionString("TourAgency")
//        ?? throw new InvalidOperationException("Connection string not found."));

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();