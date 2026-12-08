namespace CampusMarket.Features.Listings.AddFavorite;

public sealed record AddFavoriteCommand(Guid ListingId, Guid MemberId);
