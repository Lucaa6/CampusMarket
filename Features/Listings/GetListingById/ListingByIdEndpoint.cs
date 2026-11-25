using System.Security.Claims;
using CampusMarket.Domain.Listings;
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
        ClaimsPrincipal user,
        IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetListingByIdQuery(id), cancellationToken);

        if (!result.IsSuccess)
            return ProblemResults.NotFound(result.Error!.Message);

        if (result.Value!.Status == ListingStatus.Draft)
        {
            var currentUserId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
            if (!Guid.TryParse(currentUserId, out var parsedUserId) || parsedUserId != result.Value.SellerId)
                return ProblemResults.NotFound("Listing not found.");
        }

        return TypedResults.Ok(result.Value);
    }
}
