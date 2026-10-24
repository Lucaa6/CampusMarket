using System.Text.Json.Serialization;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings;
using CampusMarket.Features.Members;
using CampusMarket.Features.Shared;
using CampusMarket.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

builder.Services.AddSingleton<IListingRepository, InMemoryListingRepository>();
builder.Services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
builder.Services.AddSingleton<MemberDirectory>();
builder.Services.AddCqrsHandlers();

var app = builder.Build();

app.MapGet("/", () => "CampusMarket API");

app.MapListingsEndpoints();
app.MapMembersEndpoints();

app.Run();
