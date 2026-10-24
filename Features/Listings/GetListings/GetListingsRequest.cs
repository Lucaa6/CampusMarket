using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.GetListings;

public sealed record GetListingsRequest(string? Category, ListingStatus? Status);
