using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.GetListingById;

public static class ListingByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", Handle).WithName("GetListingById");

    private static async Task<Results<Ok<GetListingByIdResponse>, NotFound<ProblemDetails>>> Handle(
        Guid id,
        IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetListingByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.NotFound(result.Error!.Message);
    }
}
