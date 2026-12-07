using System.Net;
using System.Net.Http.Json;
using CampusMarket.Features.Listings.PriceSuggestion;
using CampusMarket.IntegrationTests.Support;
using FluentAssertions;
using Xunit;

namespace CampusMarket.IntegrationTests.Features.Listings;

public class SuggestedPriceEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Given_ValidRequest_When_SuggestingPrice_Then_Returns200WithRange()
    {
        var request = new
        {
            category = "Books",
            condition = "Good",
            ageInMonths = 6,
            listPrice = 100m
        };

        var response = await Client.PostAsJsonAsync("/api/v1/listings/price-suggestion", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<SuggestPriceResponse>();
        payload.Should().NotBeNull();
        payload!.SuggestedPrice.Should().BeGreaterThan(0);
        payload.MaxPrice.Should().BeGreaterThanOrEqualTo(payload.MinPrice);
        payload.Currency.Should().Be("RON");
    }

    [Fact]
    public async Task Given_UnknownCategory_When_SuggestingPrice_Then_ReturnsColdStartFallback()
    {
        var request = new
        {
            category = "Other",
            condition = "Good",
            ageInMonths = 6,
            listPrice = 100m
        };

        var response = await Client.PostAsJsonAsync("/api/v1/listings/price-suggestion", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<SuggestPriceResponse>();
        payload.Should().NotBeNull();
        payload!.IsColdStart.Should().BeTrue();
        payload.SuggestedPrice.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Given_InvalidListPrice_When_SuggestingPrice_Then_Returns400()
    {
        var request = new
        {
            category = "Books",
            condition = "New",
            ageInMonths = 0,
            listPrice = -10m
        };

        var response = await Client.PostAsJsonAsync("/api/v1/listings/price-suggestion", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
