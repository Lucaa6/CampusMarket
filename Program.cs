using System.Text.Json.Serialization;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Listings;
using CampusMarket.Features.Members;
using CampusMarket.Features.Reservations;
using CampusMarket.Features.Shared;
using CampusMarket.Infrastructure.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=campusmarket.db";

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IListingRepository, EfListingRepository>();
builder.Services.AddScoped<IMemberRepository, EfMemberRepository>();
builder.Services.AddScoped<IReservationRepository, EfReservationRepository>();
builder.Services.AddScoped<MemberDirectory>();
builder.Services.AddCqrsHandlers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.MapGet("/", () => "CampusMarket API");

app.MapListingsEndpoints();
app.MapMembersEndpoints();
app.MapReservationsEndpoints();

app.Run();

public partial class Program;