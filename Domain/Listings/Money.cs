namespace CampusMarket.Domain.Listings;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency = "RON")
    {
        if (amount <= 0)
            throw new ArgumentException("Price amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty.");

        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }
}