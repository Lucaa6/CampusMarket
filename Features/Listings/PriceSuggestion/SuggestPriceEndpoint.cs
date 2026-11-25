using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.PriceSuggestion;

public static class SuggestPriceEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/price-suggestion", Handle).WithName("SuggestPriceV1");

    private static async Task<Results<Ok<SuggestPriceResponse>, BadRequest<ProblemDetails>>> Handle(
        [FromBody] SuggestPriceRequest request,
        [FromServices] IQueryHandler<SuggestPriceQuery, Result<SuggestPriceResponse>> handler,
        CancellationToken cancellationToken)
    {
        var query = new SuggestPriceQuery(
            request.Category,
            request.Condition,
            request.AgeInMonths,
            request.ListPrice);

        var result = await handler.HandleAsync(query, cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return ProblemResults.Invalid(result.Error!.Message);
    }
}
