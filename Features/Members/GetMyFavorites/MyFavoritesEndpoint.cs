using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.GetMyFavorites;

public static class MyFavoritesEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}/favorites", Handle).WithName("GetMyFavorites").RequireAuthorization();

    private static async Task<Results<Ok<GetMyFavoritesResponse>, NotFound<ProblemDetails>>> Handle(
        Guid id,
        IQueryHandler<GetMyFavoritesQuery, Result<GetMyFavoritesResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetMyFavoritesQuery(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.NotFound(result.Error!.Message);
    }
}
