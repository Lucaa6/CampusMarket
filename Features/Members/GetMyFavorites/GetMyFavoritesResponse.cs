using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMyFavorites;

public sealed record FavoriteItem(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    MoneyResponse AskingPrice,
    ListingStatus Status,
    string? ImageUrl)
{
    public static FavoriteItem From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition,
        MoneyResponse.From(l.AskingPrice), l.Status, l.ImageUrl);
}

public sealed record GetMyFavoritesResponse(int Count, IReadOnlyList<FavoriteItem> Items);
