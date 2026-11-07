using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.ReserveListing;

public static class ReserveListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/reserve", Handle).WithName("ReserveListing").RequireAuthorization();

    private static Results<Ok<ReserveListingResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        Guid id,
        ReserveListingRequest request,
        ICommandHandler<ReserveListingCommand, Result<ReserveListingResponse>> handler)
    {
        var result = handler.Handle(new ReserveListingCommand(id, request.BuyerId));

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

