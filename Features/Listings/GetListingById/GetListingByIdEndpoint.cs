using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.GetListingById;

public static class GetListingByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", Handle).WithName("GetListingById");

    private static Results<Ok<GetListingByIdResponse>, NotFound<ProblemDetails>> Handle(
        Guid id,
        IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>> handler)
    {
        var result = handler.Handle(new GetListingByIdQuery(id));

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.NotFound(result.Error!.Message);
    }
}
