using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.UpdateListing;

public sealed record UpdateListingResponse(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    MoneyResponse AskingPrice,
    ListingStatus Status,
    int Version,
    DateTimeOffset CreatedAt)
{
    public static UpdateListingResponse From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition, l.AgeInMonths,
        MoneyResponse.From(l.AskingPrice), l.Status, l.Version, l.CreatedAt);
}
