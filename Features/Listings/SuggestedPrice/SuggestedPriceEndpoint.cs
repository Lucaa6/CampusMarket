using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CampusMarket.Features.Listings.SuggestedPrice;

public static class SuggestedPriceEndpoint
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/suggest-price", (string category, string condition, decimal originalPrice) =>
            {
                decimal discountFactor = condition.ToLower() switch
                {
                    "new" => 0.0m,
                    "likenew" => 0.15m,
                    "good" => 0.30m,
                    "fair" => 0.50m,
                    "poor" => 0.70m,
                    _ => 0.25m
                };

                decimal suggestedPrice = originalPrice - (originalPrice * discountFactor);

                return Results.Ok(new 
                {
                    Category = category,
                    Condition = condition,
                    OriginalPrice = originalPrice,
                    SuggestedPrice = Math.Round(suggestedPrice, 2),
                    DiscountApplied = $"{discountFactor * 100}%",
                    Message = "Preț calculat pe baza gradului de uzură pentru piața din campus."
                });
            })
            .WithName("SuggestPrice")
            .WithSummary("Sistem automat de estimare a prețului (AI Pricing)");
    }
}