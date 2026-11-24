using System.Text.Json.Serialization;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Listings;
using CampusMarket.Features.Members;
using CampusMarket.Features.Reservations;
using CampusMarket.Features.Shared;
using CampusMarket.Infrastructure;
using CampusMarket.Infrastructure.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=campusmarket.db";

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Adăugat pentru Health Check (monitorizarea stării aplicației)
builder.Services.AddHealthChecks();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IListingRepository, EfListingRepository>();
builder.Services.AddScoped<IMemberRepository, EfMemberRepository>();
builder.Services.AddScoped<IReservationRepository, EfReservationRepository>();
builder.Services.AddScoped<MemberDirectory>();
builder.Services.AddCqrsHandlers();
builder.Services.AddHostedService<ReservationExpiryWorker>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };
    });


builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("Frontend");

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    // JSON description of every endpoint: /openapi/v1.json
    app.MapOpenApi();
}

app.MapGet("/", () => "CampusMarket API");


app.UseAuthentication();
app.UseAuthorization();

// Endpoint-ul de Health Check adăugat simbolic pentru producție
app.MapHealthChecks("/health");

app.MapListingsEndpoints();
app.MapMembersEndpoints();
app.MapReservationsEndpoints();

app.Run();

public partial class Program;