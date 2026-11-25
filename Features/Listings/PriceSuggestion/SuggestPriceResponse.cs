namespace CampusMarket.Features.Listings.PriceSuggestion;

public sealed record SuggestPriceResponse(
    decimal SuggestedPrice,
    decimal MinPrice,
    decimal MaxPrice,
    decimal Rmse,
    string Currency,
    bool IsColdStart,
    string? Message);
