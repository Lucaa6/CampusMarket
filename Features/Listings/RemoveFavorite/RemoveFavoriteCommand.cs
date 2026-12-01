namespace CampusMarket.Features.Listings.RemoveFavorite;

public sealed record RemoveFavoriteCommand(Guid ListingId, Guid MemberId);
