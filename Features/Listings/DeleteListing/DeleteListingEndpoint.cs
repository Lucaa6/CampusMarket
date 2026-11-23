using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.DeleteListing;

public static class DeleteListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteListing").RequireAuthorization();

    private static async Task<Results<NoContent, NotFound<ProblemDetails>>> Handle(
        Guid id,
        ICommandHandler<DeleteListingCommand, Result> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new DeleteListingCommand(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : ProblemResults.NotFound(result.Error!.Message);
    }
}
