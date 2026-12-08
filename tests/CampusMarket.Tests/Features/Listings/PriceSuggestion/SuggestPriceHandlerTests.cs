using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.PriceSuggestion;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace CampusMarket.Tests.Features.Listings.PriceSuggestion;

public sealed class SuggestPriceHandlerTests
{
    private readonly FakeListingRepository _repository = new();
    private readonly IServiceProvider _emptyServices = new ServiceCollection().BuildServiceProvider();
    private readonly PriceModelMetadata _metadata = new(
        Rmse: 25m,
        KnownCategories: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Books", "Laptops" });

    private SuggestPriceHandler CreateHandler() => new(_emptyServices, _repository, _metadata);

    [Theory]
    [InlineData("", 6, 100, "Category is required.")]
    [InlineData("Books", -1, 100, "AgeInMonths cannot be negative.")]
    [InlineData("Books", 6, 0, "ListPrice must be greater than zero.")]
    public async Task InvalidInput_ReturnsValidationError(
        string category,
        int ageInMonths,
        decimal listPrice,
        string expectedMessage)
    {
        var result = await CreateHandler().HandleAsync(
            new SuggestPriceQuery(category, ListingCondition.Good, ageInMonths, listPrice),
            CancellationToken.None);

        result.Error.Should().Be(Error.Validation(expectedMessage));
    }

    [Fact]
    public async Task WhenModelNotLoaded_ReturnsFallbackEstimationWithRmseRange()
    {
        var result = await CreateHandler().HandleAsync(
            new SuggestPriceQuery("Books", ListingCondition.Good, 10, 100m),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var value = result.Value!;
        value.IsColdStart.Should().BeTrue();
        value.Currency.Should().Be("RON");
        value.Rmse.Should().Be(25m);
        value.SuggestedPrice.Should().BeGreaterThan(0);
        value.MinPrice.Should().Be(Math.Max(1m, value.SuggestedPrice - 25m));
        value.MaxPrice.Should().Be(value.SuggestedPrice + 25m);
        value.Message.Should().Contain("Modelul ML.NET nu este încărcat");
    }
}
