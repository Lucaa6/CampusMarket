using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed record CreateListingRequest(
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal Price,
    string Currency = "RON",
    string? ImageUrl = null);
