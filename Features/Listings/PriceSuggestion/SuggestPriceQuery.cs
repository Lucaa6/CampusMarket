using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.PriceSuggestion;

public sealed record SuggestPriceQuery(
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal ListPrice);
