using System.Globalization;
using System.Text.Json;
using Microsoft.ML;

namespace CampusMarket.Trainer;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var baseDir = AppContext.BaseDirectory;
        var projectDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
        var dataDir = Path.Combine(projectDir, "data");
        var csvPath = Path.Combine(dataDir, "synthetic_sales.csv");
        var modelOutputPath = Path.Combine(projectDir, "price-model.zip");
        var metadataOutputPath = Path.Combine(projectDir, "model-metadata.json");

        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"Dataset not found. Generating synthetic dataset at: {csvPath}");
            var generator = new SyntheticDataGenerator(seed: 42);
            await generator.GenerateAsync(csvPath, count: 2000);
            Console.WriteLine("Synthetic dataset generated successfully.");
        }
        else
        {
            Console.WriteLine($"Using existing dataset at: {csvPath}");
        }

        var mlContext = new MLContext(seed: 42);

        var dataView = mlContext.Data.LoadFromTextFile<ModelInput>(
            csvPath,
            hasHeader: true,
            separatorChar: ',');

        Console.WriteLine("Training regression model (FastTree)...");
        var trainer = new ModelTrainer(mlContext);
        var (model, metrics, schema) = trainer.TrainAndEvaluate(dataView);

        PrintMetricsTable(metrics);

        mlContext.Model.Save(model, schema, modelOutputPath);
        Console.WriteLine($"Model saved to: {modelOutputPath}");

        var metadata = new
        {
            ModelType = "FastTreeRegression",
            CreatedAtUtc = DateTimeOffset.UtcNow,
            TrainingSamples = 2000,
            Metrics = new
            {
                FastTree = new
                {
                    MAE = Math.Round(metrics.MeanAbsoluteError, 4),
                    RMSE = Math.Round(metrics.RootMeanSquaredError, 4),
                    R2 = Math.Round(metrics.RSquared, 4)
                },
                Baseline = new
                {
                    MAE = Math.Round(metrics.BaselineMeanAbsoluteError, 4),
                    RMSE = Math.Round(metrics.BaselineRootMeanSquaredError, 4),
                    R2 = Math.Round(metrics.BaselineRSquared, 4)
                }
            }
        };

        var metadataJson = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(metadataOutputPath, metadataJson);
        Console.WriteLine($"Metadata saved to: {metadataOutputPath}");

        return 0;
    }

    private static void PrintMetricsTable(EvaluationMetricsResult metrics)
    {
        Console.WriteLine();
        Console.WriteLine("==========================================================================");
        Console.WriteLine("                         MODEL EVALUATION RESULTS                         ");
        Console.WriteLine("==========================================================================");
        Console.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            "{0,-18} | {1,-15} | {2,-15} | {3,-15}",
            "Model", "MAE", "RMSE", "R²"));
        Console.WriteLine("--------------------------------------------------------------------------");
        Console.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            "{0,-18} | {1,-15:F4} | {2,-15:F4} | {3,-15:F4}",
            "FastTree", metrics.MeanAbsoluteError, metrics.RootMeanSquaredError, metrics.RSquared));
        Console.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            "{0,-18} | {1,-15:F4} | {2,-15:F4} | {3,-15:F4}",
            "Baseline (Avg/Cat)", metrics.BaselineMeanAbsoluteError, metrics.BaselineRootMeanSquaredError, metrics.BaselineRSquared));
        Console.WriteLine("--------------------------------------------------------------------------");

        if (metrics.MeanAbsoluteError < metrics.BaselineMeanAbsoluteError)
        {
            var improvement = (1.0 - (metrics.MeanAbsoluteError / metrics.BaselineMeanAbsoluteError)) * 100.0;
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "Result: FastTree beats Category Average Baseline by {0:F2}% lower MAE.",
                improvement));
        }
        else
        {
            Console.WriteLine("Result: FastTree did not beat Baseline.");
        }
        Console.WriteLine("==========================================================================");
        Console.WriteLine();
    }
}
