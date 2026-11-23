using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CampusMarket.IntegrationTests.Features.Listings;

public class SuggestedPriceEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SuggestedPriceEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("new", 100, 100)]      // 0% reducere
    [InlineData("likenew", 100, 85)]   // 15% reducere
    [InlineData("good", 100, 70)]      // 30% reducere
    [InlineData("fair", 100, 50)]      // 50% reducere
    [InlineData("poor", 100, 30)]      // 70% reducere
    [InlineData("unknown", 100, 75)]   // Default 25% reducere
    public async Task SuggestPrice_CalculatesCorrectly_ForAllConditions(string condition, decimal originalPrice, decimal expectedPrice)
    {
        // Apelăm endpoint-ul fix cum ar face-o interfața (Swagger)
        var response = await _client.GetFromJsonAsync<PriceResponse>(
            $"/api/v1/listings/suggest-price?category=Test&condition={condition}&originalPrice={originalPrice}");

        // Verificăm dacă prețul sugerat de AI-ul tău este corect
        Assert.NotNull(response);
        Assert.Equal(expectedPrice, response.SuggestedPrice);
    }

    // Un record mic doar pentru a citi răspunsul JSON
    private record PriceResponse(decimal SuggestedPrice);
}