using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.AddFavorite;

public static class AddFavoriteEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/favorite", Handle).WithName("AddFavorite").RequireAuthorization();

    private static async Task<Results<Ok<AddFavoriteResponse>, NotFound<ProblemDetails>, Conflict<ProblemDetails>, BadRequest<ProblemDetails>>> Handle(
        Guid id,
        AddFavoriteRequest request,
        ICommandHandler<AddFavoriteCommand, Result<AddFavoriteResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new AddFavoriteCommand(id, request.MemberId), cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => ProblemResults.NotFound(result.Error!.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}
