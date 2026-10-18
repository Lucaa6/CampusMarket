using CampusMarket.Common;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Ai.SuggestPrice;

public sealed record SuggestPriceQuery(string? Category, ListingCondition Condition, int AgeInMonths, decimal ListPrice);

/// <summary>A suggestion with an approximate range, never a decision: the seller chooses the final price.</summary>
public sealed record PriceSuggestion(decimal SuggestedPrice, decimal RangeLow, decimal RangeHigh, string Currency, string Source);

/// <summary>The port. The handler only knows this interface; the implementation comes from Ai:Provider.</summary>
public interface IPriceSuggester
{
    Result<PriceSuggestion> Suggest(SuggestPriceQuery query);
}

public sealed class SuggestPriceHandler(IPriceSuggester suggester) : IHandler<SuggestPriceQuery, PriceSuggestion>
{
    public Result<PriceSuggestion> Handle(SuggestPriceQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Category))
            return Error.Validation("price.invalid_category", "Category cannot be empty.");

        if (!Enum.IsDefined(query.Condition))
            return Error.Validation("price.invalid_condition", "Condition must be New, Good or Worn.");

        if (query.AgeInMonths < 0)
            return Error.Validation("price.invalid_age", "Product age cannot be negative.");

        if (query.ListPrice <= 0)
            return Error.Validation("price.invalid_list_price", "List price must be greater than zero.");

        return suggester.Suggest(query);
    }
}

/// <summary>Deterministic stand-in for tests and local runs: a fixed formula, no model involved.</summary>
public sealed class FakePriceSuggester : IPriceSuggester
{
    public Result<PriceSuggestion> Suggest(SuggestPriceQuery query)
    {
        var conditionFactor = query.Condition switch
        {
            ListingCondition.New => 0.90m,
            ListingCondition.Good => 0.70m,
            _ => 0.45m
        };

        var ageFactor = Math.Max(0.30m, (decimal)Math.Pow(0.985, query.AgeInMonths));
        var suggested = Math.Round(query.ListPrice * conditionFactor * ageFactor, 2);

        return new PriceSuggestion(
            suggested,
            Math.Round(suggested * 0.90m, 2),
            Math.Round(suggested * 1.10m, 2),
            "RON",
            "fake");
    }
}

/// <summary>Used when the configured provider has no implementation yet: the endpoint answers 503.</summary>
public sealed class UnavailablePriceSuggester(string provider) : IPriceSuggester
{
    public Result<PriceSuggestion> Suggest(SuggestPriceQuery query) =>
        Error.Unavailable("ai.model_unavailable", $"The price model is not available (Ai:Provider = '{provider}').");
}

public static class SuggestPriceEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/listings/price-suggestion",
            (SuggestPriceQuery query, IHandler<SuggestPriceQuery, PriceSuggestion> handler) =>
                handler.Handle(query).ToHttp());
}
