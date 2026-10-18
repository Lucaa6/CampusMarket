using System.Text.Json.Serialization;
using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features;
using CampusMarket.Features.Ai.SuggestPrice;
using CampusMarket.Features.Reservations.ExpireReservations;
using CampusMarket.Infrastructure;
using CampusMarket.Infrastructure.Sqlite;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(TimeProvider.System);

// Storage: Sqlite (EF Core, default) or InMemory (tests, quick experiments)
var storage = builder.Configuration["Storage:Provider"] ?? "Sqlite";
var useSqlite = !storage.Equals("InMemory", StringComparison.OrdinalIgnoreCase);
if (useSqlite)
{
    builder.Services.AddSqliteStorage(
        builder.Configuration.GetConnectionString("CampusMarket") ?? "Data Source=campusmarket.db");
}
else
{
    // One shared store so the unit of work can commit several aggregates atomically
    builder.Services.AddSingleton<InMemoryStore>();
    builder.Services.AddSingleton<IListingRepository, InMemoryListingRepository>();
    builder.Services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
    builder.Services.AddSingleton<IUnitOfWork, InMemoryUnitOfWork>();
}

// Slices
builder.Services.AddHandlers(typeof(Program).Assembly);

// Reservation expiry: lazy release on reserve + a periodic sweep
builder.Services.AddScoped<ReservationExpiryService>();
builder.Services.AddHostedService<ReservationExpiryWorker>();

// AI port: Ai:Provider = Fake | MlNet (MlNet is not implemented yet, so it answers 503)
var aiProvider = builder.Configuration["Ai:Provider"] ?? "Fake";
if (aiProvider.Equals("Fake", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddSingleton<IPriceSuggester, FakePriceSuggester>();
else
    builder.Services.AddSingleton<IPriceSuggester>(new UnavailablePriceSuggester(aiProvider));

var app = builder.Build();

if (useSqlite)
    app.EnsureSqliteCreated();

app.MapGet("/", () => "CampusMarket API");
app.MapCampusMarketEndpoints();

app.Run();

// Lets integration tests use WebApplicationFactory<Program>.
public partial class Program;
