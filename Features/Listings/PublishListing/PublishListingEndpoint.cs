using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.PublishListing;

public static class PublishListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/publish", Handle).WithName("PublishListing").RequireAuthorization();

    private static Results<Ok<PublishListingResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>> Handle(
        Guid id,
        ICommandHandler<PublishListingCommand, Result<PublishListingResponse>> handler)
    {
        var result = handler.Handle(new PublishListingCommand(id));

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => ProblemResults.NotFound(result.Error!.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}

