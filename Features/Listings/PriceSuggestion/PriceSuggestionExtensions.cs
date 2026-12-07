using System.Text.Json;
using Microsoft.Extensions.ML;

namespace CampusMarket.Features.Listings.PriceSuggestion;

public static class PriceSuggestionExtensions
{
    private const string ModelName = "PriceSuggestionModel";
    private const decimal DefaultRmse = 72.17m;

    private static readonly string[] DefaultKnownCategories =
    [
        "Laptops",
        "Books",
        "Electronics",
        "Textbooks",
        "Lab Equipment",
        "Problem Sets"
    ];

    public static IServiceCollection AddPriceSuggestionModel(this IServiceCollection services)
    {
        var modelPath = Path.Combine(AppContext.BaseDirectory, "price-model.zip");
        var metadataPath = Path.Combine(AppContext.BaseDirectory, "model-metadata.json");

        var modelRmse = ReadRmseFromMetadata(metadataPath);
        var knownCategories = new HashSet<string>(DefaultKnownCategories, StringComparer.OrdinalIgnoreCase);

        services.AddSingleton(new PriceModelMetadata(modelRmse, knownCategories));

        if (File.Exists(modelPath))
        {
            services.AddPredictionEnginePool<PriceModelInput, PriceModelOutput>()
                .FromFile(modelName: ModelName, filePath: modelPath, watchForChanges: true);
        }

        return services;
    }

    public static WebApplication UsePriceSuggestionModel(this WebApplication app)
    {
        var modelPath = Path.Combine(AppContext.BaseDirectory, "price-model.zip");
        var metadata = app.Services.GetRequiredService<PriceModelMetadata>();
        var predictionPool = app.Services.GetService<PredictionEnginePool<PriceModelInput, PriceModelOutput>>();

        if (predictionPool is not null)
        {
            var loadedEngine = predictionPool.GetPredictionEngine(ModelName);
            predictionPool.ReturnPredictionEngine(ModelName, loadedEngine);
            app.Logger.LogInformation("ML.NET price-model.zip loaded at startup (RMSE: {Rmse:F2}).", metadata.Rmse);
        }
        else
        {
            app.Logger.LogWarning(
                "ML.NET price-model.zip not found at {ModelPath}. Price suggestion will use fallback estimation.",
                modelPath);
        }

        return app;
    }

    private static decimal ReadRmseFromMetadata(string metadataPath)
    {
        if (!File.Exists(metadataPath))
            return DefaultRmse;

        using var doc = JsonDocument.Parse(File.ReadAllText(metadataPath));
        if (doc.RootElement.TryGetProperty("Metrics", out var metricsEl) &&
            metricsEl.TryGetProperty("FastTree", out var fastTreeEl) &&
            fastTreeEl.TryGetProperty("RMSE", out var rmseEl) &&
            rmseEl.TryGetDecimal(out var parsedRmse))
        {
            return parsedRmse;
        }

        return DefaultRmse;
    }
}
