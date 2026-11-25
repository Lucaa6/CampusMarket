using Microsoft.ML.Data;

namespace CampusMarket.Features.Listings.PriceSuggestion;

public sealed class PriceModelInput
{
    [LoadColumn(0)]
    public string Category { get; set; } = string.Empty;

    [LoadColumn(1)]
    public string Condition { get; set; } = string.Empty;

    [LoadColumn(2)]
    public float AgeInMonths { get; set; }

    [LoadColumn(3)]
    public float ListPrice { get; set; }

    [LoadColumn(4)]
    public float SoldPrice { get; set; }
}

public sealed class PriceModelOutput
{
    [ColumnName("Score")]
    public float Score { get; set; }
}

public sealed record PriceModelMetadata(
    decimal Rmse,
    IReadOnlySet<string> KnownCategories);
