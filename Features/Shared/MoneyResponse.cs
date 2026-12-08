using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Shared;

public sealed record MoneyResponse(decimal Amount, string Currency)
{
    public static MoneyResponse From(Money money) => new(money.Amount, money.Currency);
}
