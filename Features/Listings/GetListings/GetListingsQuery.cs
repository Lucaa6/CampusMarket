using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.GetListings;

public sealed record GetListingsQuery(
    string? Category,
    ListingStatus? Status,
    string? SearchTerm,
    ListingCondition? Condition,
    int PageNumber,
    int PageSize);
