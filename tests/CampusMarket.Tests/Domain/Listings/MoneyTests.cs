using CampusMarket.Domain.Listings;

namespace CampusMarket.Tests.Domain.Listings;

public sealed class MoneyTests
{
    [Fact]
    public void Given_PositiveAmount_When_Creating_Then_KeepsAmount()
    {
        // Arrange
        var amount = 49.99m;

        // Act
        var money = new Money(amount);

        // Assert
        money.Amount.Should().Be(49.99m);
    }

    [Fact]
    public void Given_NoCurrency_When_Creating_Then_DefaultsToRon()
    {
        // Arrange
        var amount = 10m;

        // Act
        var money = new Money(amount);

        // Assert
        money.Currency.Should().Be("RON");
    }

    [Fact]
    public void Given_LowercaseCurrencyWithSpaces_When_Creating_Then_NormalizesToUppercase()
    {
        // Arrange
        var currency = "  eur ";

        // Act
        var money = new Money(10m, currency);

        // Assert
        money.Currency.Should().Be("EUR");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void Given_NonPositiveAmount_When_Creating_Then_ThrowsArgumentException(double amount)
    {
        // Arrange
        var value = (decimal)amount;

        // Act
        var act = () => new Money(value);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Price amount must be greater than zero.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Given_BlankCurrency_When_Creating_Then_ThrowsArgumentException(string currency)
    {
        // Arrange
        var amount = 10m;

        // Act
        var act = () => new Money(amount, currency);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Currency cannot be empty.");
    }

    [Fact]
    public void Given_TwoMoneyWithSameValues_When_Comparing_Then_AreEqual()
    {
        // Arrange
        var first = new Money(10m, "ron");
        var second = new Money(10m, "RON");

        // Act
        var areEqual = first == second;

        // Assert
        areEqual.Should().BeTrue();
    }
}
