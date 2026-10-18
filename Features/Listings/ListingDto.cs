using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings;

public sealed record ListingDto(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal AskingPrice,
    string Currency,
    ListingStatus Status,
    int Version,
    DateTimeOffset CreatedAt)
{
    public static ListingDto From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition, l.AgeInMonths,
        l.AskingPrice.Amount, l.AskingPrice.Currency, l.Status, l.Version, l.CreatedAt);
}
