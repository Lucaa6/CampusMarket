using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.GetListings;

public static class GetListingsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetListings");

    private static Results<Ok<GetListingsResponse>, BadRequest<ProblemDetails>> Handle(
        [AsParameters] GetListingsRequest request,
        IQueryHandler<GetListingsQuery, Result<GetListingsResponse>> handler)
    {
        var result = handler.Handle(new GetListingsQuery(
            request.Category,
            request.Status,
            request.SearchTerm,
            request.Condition,
            request.PageNumber,
            request.PageSize));

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.Invalid(result.Error!.Message);
    }
}
