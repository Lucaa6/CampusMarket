using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.PriceSuggestion;

public sealed record SuggestPriceRequest(
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal ListPrice);
