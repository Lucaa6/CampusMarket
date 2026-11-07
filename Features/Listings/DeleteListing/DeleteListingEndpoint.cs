using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.DeleteListing;

public static class DeleteListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteListing").RequireAuthorization();

    private static Results<NoContent, NotFound<ProblemDetails>> Handle(
        Guid id,
        ICommandHandler<DeleteListingCommand, Result> handler)
    {
        var result = handler.Handle(new DeleteListingCommand(id));

        return result.IsSuccess
            ? TypedResults.NoContent()
            : ProblemResults.NotFound(result.Error!.Message);
    }
}
