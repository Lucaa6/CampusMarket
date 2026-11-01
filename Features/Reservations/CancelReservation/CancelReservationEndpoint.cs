using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Reservations.CancelReservation;

public static class CancelReservationEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/cancel", Handle).WithName("CancelReservation");

    private static Results<Ok<CancelReservationResponse>, NotFound, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        Guid id,
        ICommandHandler<CancelReservationCommand, Result<CancelReservationResponse>> handler)
    {
        var result = handler.Handle(new CancelReservationCommand(id));

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => TypedResults.NotFound(),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}

