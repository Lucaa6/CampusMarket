using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Listings.GetListings;

public static class GetListingsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetListings");

    private static Ok<GetListingsResponse> Handle(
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
        return TypedResults.Ok(result.Value!);
    }
}
