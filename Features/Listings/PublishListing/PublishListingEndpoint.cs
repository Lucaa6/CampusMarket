using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.PublishListing;

public static class PublishListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/publish", Handle).WithName("PublishListing").RequireAuthorization();

    private static async Task<Results<Ok<PublishListingResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>>> Handle(
        Guid id,
        ICommandHandler<PublishListingCommand, Result<PublishListingResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new PublishListingCommand(id), cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => ProblemResults.NotFound(result.Error!.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}

