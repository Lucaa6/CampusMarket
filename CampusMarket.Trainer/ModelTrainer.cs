using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.FastTree;

namespace CampusMarket.Trainer;

public sealed class ModelTrainer(MLContext mlContext)
{
    private readonly MLContext _mlContext = mlContext;

    public (ITransformer Model, EvaluationMetricsResult Metrics, DataViewSchema Schema) TrainAndEvaluate(IDataView dataView)
    {
        var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2, seed: 42);

        var pipeline = _mlContext.Transforms.Categorical.OneHotEncoding(
                outputColumnName: "CategoryEncoded",
                inputColumnName: nameof(ModelInput.Category))
            .Append(_mlContext.Transforms.Categorical.OneHotEncoding(
                outputColumnName: "ConditionEncoded",
                inputColumnName: nameof(ModelInput.Condition)))
            .Append(_mlContext.Transforms.Concatenate(
                "Features",
                "CategoryEncoded",
                "ConditionEncoded",
                nameof(ModelInput.AgeInMonths),
                nameof(ModelInput.ListPrice)))
            .Append(_mlContext.Regression.Trainers.FastTree(new FastTreeRegressionTrainer.Options
            {
                LabelColumnName = nameof(ModelInput.SoldPrice),
                FeatureColumnName = "Features",
                NumberOfLeaves = 20,
                NumberOfTrees = 100,
                MinimumExampleCountPerLeaf = 10,
                LearningRate = 0.1
            }));

        var model = pipeline.Fit(split.TrainSet);

        var predictions = model.Transform(split.TestSet);
        var regressionMetrics = _mlContext.Regression.Evaluate(
            predictions,
            labelColumnName: nameof(ModelInput.SoldPrice),
            scoreColumnName: "Score");

        var trainRows = _mlContext.Data.CreateEnumerable<ModelInput>(split.TrainSet, reuseRowObject: false).ToList();
        var testRows = _mlContext.Data.CreateEnumerable<ModelInput>(split.TestSet, reuseRowObject: false).ToList();

        var baselineMetrics = ComputeBaselineMetrics(trainRows, testRows);

        var metricsResult = new EvaluationMetricsResult(
            MeanAbsoluteError: regressionMetrics.MeanAbsoluteError,
            RootMeanSquaredError: regressionMetrics.RootMeanSquaredError,
            RSquared: regressionMetrics.RSquared,
            BaselineMeanAbsoluteError: baselineMetrics.Mae,
            BaselineRootMeanSquaredError: baselineMetrics.Rmse,
            BaselineRSquared: baselineMetrics.R2);

        return (model, metricsResult, split.TrainSet.Schema);
    }

    private static (double Mae, double Rmse, double R2) ComputeBaselineMetrics(
        IReadOnlyList<ModelInput> trainRows,
        IReadOnlyList<ModelInput> testRows)
    {
        if (testRows.Count == 0)
        {
            return (0, 0, 0);
        }

        var globalMean = trainRows.Count > 0 ? trainRows.Average(r => (double)r.SoldPrice) : 0.0;

        var categoryMeans = trainRows
            .GroupBy(r => r.Category, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Average(r => (double)r.SoldPrice), StringComparer.OrdinalIgnoreCase);

        var testActuals = testRows.Select(r => (double)r.SoldPrice).ToList();
        var testPredictions = testRows
            .Select(r => categoryMeans.TryGetValue(r.Category, out var mean) ? mean : globalMean)
            .ToList();

        var absoluteErrors = testActuals.Zip(testPredictions, (actual, pred) => Math.Abs(actual - pred)).ToList();
        var squaredErrors = testActuals.Zip(testPredictions, (actual, pred) => Math.Pow(actual - pred, 2)).ToList();

        var mae = absoluteErrors.Average();
        var rmse = Math.Sqrt(squaredErrors.Average());

        var testMean = testActuals.Average();
        var totalVariance = testActuals.Sum(actual => Math.Pow(actual - testMean, 2));
        var residualVariance = squaredErrors.Sum();

        var r2 = totalVariance > 0.00001 ? 1.0 - (residualVariance / totalVariance) : 0.0;

        return (mae, rmse, r2);
    }
}

