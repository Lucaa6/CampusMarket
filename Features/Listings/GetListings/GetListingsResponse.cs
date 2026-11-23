using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.GetListings;

public sealed record GetListingsItem(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    MoneyResponse AskingPrice,
    ListingStatus Status)
{
    public static GetListingsItem From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition,
        MoneyResponse.From(l.AskingPrice), l.Status);
}

public sealed record GetListingsResponse(int Count, IReadOnlyList<GetListingsItem> Items);
