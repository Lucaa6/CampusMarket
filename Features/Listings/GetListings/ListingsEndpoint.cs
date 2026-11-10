using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.GetListings;

public static class ListingsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetListings");

    private static async Task<Results<Ok<GetListingsResponse>, BadRequest<ProblemDetails>>> Handle(
        [AsParameters] GetListingsRequest request,
        IQueryHandler<GetListingsQuery, Result<GetListingsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetListingsQuery(
            request.Category,
            request.Status,
            request.SearchTerm,
            request.Condition,
            request.PageNumber,
            request.PageSize), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.Invalid(result.Error!.Message);
    }
}
