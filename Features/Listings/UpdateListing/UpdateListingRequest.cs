using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.UpdateListing;

public sealed record UpdateListingRequest(
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal Price,
    string Currency = "RON");
