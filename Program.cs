using System.Text.Json.Serialization;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings;
using CampusMarket.Features.Members;
using CampusMarket.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Enums travel as strings ("Good"), and unknown values / raw numbers are rejected with 400.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

// The data lives in memory, so the repositories must live as long as the app.
builder.Services.AddSingleton<IListingRepository, InMemoryListingRepository>();
builder.Services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
builder.Services.AddSingleton<MemberDirectory>();

var app = builder.Build();

app.MapGet("/", () => "CampusMarket API");

app.MapListingsEndpoints();
app.MapMembersEndpoints();

app.Run();
