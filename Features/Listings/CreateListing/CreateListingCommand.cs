using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed record CreateListingCommand(
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal Price,
    string Currency,
    string? ImageUrl = null);
