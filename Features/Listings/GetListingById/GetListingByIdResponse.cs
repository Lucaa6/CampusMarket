using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.GetListingById;

public sealed record GetListingByIdResponse(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    MoneyResponse AskingPrice,
    ListingStatus Status,
    int Version,
    DateTimeOffset CreatedAt,
    int FavoritedByCount,
    string? ImageUrl)
{
    public static GetListingByIdResponse From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition, l.AgeInMonths,
        MoneyResponse.From(l.AskingPrice), l.Status, l.Version, l.CreatedAt,
        l.FavoritedBy.Count,l.ImageUrl);
}
