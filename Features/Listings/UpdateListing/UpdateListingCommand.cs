using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.UpdateListing;

public sealed record UpdateListingCommand(
    Guid Id,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal Price,
    string Currency);
