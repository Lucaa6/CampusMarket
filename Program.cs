using System.Text.Json;
using System.Text.Json.Serialization;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Listings;
using CampusMarket.Features.Listings.PriceSuggestion;
using CampusMarket.Features.Members;
using CampusMarket.Features.Reservations;
using CampusMarket.Features.Shared;
using CampusMarket.Infrastructure;
using CampusMarket.Infrastructure.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.ML;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using CampusMarket.Domain.Common;
using CampusMarket.Features.Uploads;
using CampusMarket.Infrastructure.Storage;
using Microsoft.Extensions.FileProviders;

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

var modelPath = Path.Combine(AppContext.BaseDirectory, "price-model.zip");
var metadataPath = Path.Combine(AppContext.BaseDirectory, "model-metadata.json");

var modelRmse = 72.17m;
if (File.Exists(metadataPath))
{
    using var doc = JsonDocument.Parse(await File.ReadAllTextAsync(metadataPath));
    if (doc.RootElement.TryGetProperty("Metrics", out var metricsEl) &&
        metricsEl.TryGetProperty("FastTree", out var fastTreeEl) &&
        fastTreeEl.TryGetProperty("RMSE", out var rmseEl) &&
        rmseEl.TryGetDecimal(out var parsedRmse))
    {
        modelRmse = parsedRmse;
    }
}

var knownCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "Laptops",
    "Books",
    "Electronics",
    "Textbooks",
    "Lab Equipment",
    "Problem Sets"
};

var priceMetadata = new PriceModelMetadata(modelRmse, knownCategories);
builder.Services.AddSingleton(priceMetadata);

var modelExists = File.Exists(modelPath);
if (modelExists)
{
    builder.Services.AddPredictionEnginePool<PriceModelInput, PriceModelOutput>()
        .FromFile(modelName: "PriceSuggestionModel", filePath: modelPath, watchForChanges: true);
}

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

builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

var app = builder.Build();

app.UseCors("Frontend");

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

if (modelExists)
{
    var predictionPool = app.Services.GetRequiredService<PredictionEnginePool<PriceModelInput, PriceModelOutput>>();
    var loadedEngine = predictionPool.GetPredictionEngine("PriceSuggestionModel");
    predictionPool.ReturnPredictionEngine("PriceSuggestionModel", loadedEngine);
    app.Logger.LogInformation("ML.NET price-model.zip loaded at startup (RMSE: {Rmse:F2}).", priceMetadata.Rmse);
}
else
{
    app.Logger.LogWarning("ML.NET price-model.zip not found at {ModelPath}. Price suggestion will use fallback estimation.", modelPath);
}

if (app.Environment.IsDevelopment())
{
    // JSON description of every endpoint: /openapi/v1.json
    app.MapOpenApi();
}

var webRoot = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(webRoot);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(webRoot),
    RequestPath = ""
});

app.MapGet("/", () => "CampusMarket API");


app.UseAuthentication();
app.UseAuthorization();

// Endpoint-ul de Health Check adăugat simbolic pentru producție
app.MapHealthChecks("/health");

app.MapListingsEndpoints();
app.MapMembersEndpoints();
app.MapReservationsEndpoints();
app.MapUploadImageEndpoint();

app.Run();

public partial class Program;