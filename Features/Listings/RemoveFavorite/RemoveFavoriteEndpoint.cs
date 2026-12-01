using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.RemoveFavorite;

public static class RemoveFavoriteEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}/favorite", Handle).WithName("RemoveFavorite").RequireAuthorization();

    private static async Task<Results<NoContent, NotFound<ProblemDetails>, Conflict<ProblemDetails>>> Handle(
        Guid id,
        [FromBody] RemoveFavoriteRequest request,
        ICommandHandler<RemoveFavoriteCommand, Result> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new RemoveFavoriteCommand(id, request.MemberId), cancellationToken);

        if (result.IsSuccess)
            return TypedResults.NoContent();

        return result.Error!.Type switch
        {
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.NotFound(result.Error!.Message)
        };
    }
}
