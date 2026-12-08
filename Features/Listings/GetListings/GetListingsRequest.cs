using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.GetListings;

public sealed record GetListingsRequest(
    string? Category = null, 
    ListingStatus? Status = null, 
    string? SearchTerm = null,
    ListingCondition? Condition = null,
    int PageNumber = 1, 
    int PageSize = 10);
