using System.Text.Json.Serialization;
using CampusMarket.Features.Chat;
using CampusMarket.Features.Listings;
using CampusMarket.Features.Listings.PriceSuggestion;
using CampusMarket.Features.Members;
using CampusMarket.Features.Reservations;
using CampusMarket.Features.Shared;
using CampusMarket.Features.Uploads;
using CampusMarket.Infrastructure.Sqlite;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

builder.Services
    .AddHealthChecks();

builder.Services
    .AddCampusMarketInfrastructure(builder.Configuration)
    .AddCampusMarketSecurity(builder.Configuration)
    .AddCqrsHandlers()
    .AddPriceSuggestionModel()
    .AddOpenApi();

var app = builder.Build();

app.UseCors("Frontend");

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.UsePriceSuggestionModel();

if (app.Environment.IsDevelopment())
{
    // JSON description of every endpoint: /openapi/v1.json
    app.MapOpenApi();
}

app.UseCampusMarketStaticFiles();

app.MapGet("/", () => "CampusMarket API");

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapListingsEndpoints();
app.MapMembersEndpoints();
app.MapReservationsEndpoints();
app.MapChatEndpoints();
app.MapUploadImageEndpoint();

app.Run();

public partial class Program;
