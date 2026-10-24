using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Listings.DeleteListing;

public static class DeleteListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteListing");

    private static Results<NoContent, NotFound> Handle(
        Guid id,
        ICommandHandler<DeleteListingCommand, Result> handler)
    {
        var result = handler.Handle(new DeleteListingCommand(id));

        return result.IsSuccess
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}
