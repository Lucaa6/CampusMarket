using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Infrastructure;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IListingRepository,InMemoryListingRepository>();
builder.Services.AddSingleton<IMemberRepository,InMemoryMemberRepository>();
var app = builder.Build();

app.MapGet("/", () => "CampusMarket API");


app.Run();
