using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusMarket.Features.Reservations.CancelReservation;

public static class CancelReservationEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/cancel", Handle).WithName("CancelReservation");

    private static async Task<Results<Ok<CancelReservationResponse>, NotFound, BadRequest<ProblemDetails>, Conflict<ProblemDetails>, ProblemHttpResult>> Handle(
        Guid id,
        ClaimsPrincipal user,
        ICommandHandler<CancelReservationCommand, Result<CancelReservationResponse>> handler,
        CancellationToken cancellationToken)
    {
        var currentUserId = user.GetMemberId();
        if (currentUserId is null)
            return ProblemResults.Forbidden("Missing or invalid user identity in the token.");

        var result = await handler.HandleAsync(new CancelReservationCommand(id, currentUserId.Value), cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => TypedResults.NotFound(),
            ErrorType.Forbidden => ProblemResults.Forbidden(result.Error.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}

