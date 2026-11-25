namespace CampusMarket.Trainer;

public sealed record EvaluationMetricsResult(
    double MeanAbsoluteError,
    double RootMeanSquaredError,
    double RSquared,
    double BaselineMeanAbsoluteError,
    double BaselineRootMeanSquaredError,
    double BaselineRSquared
);

