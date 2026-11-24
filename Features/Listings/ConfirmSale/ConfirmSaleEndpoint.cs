using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusMarket.Features.Listings.ConfirmSale;

public static class ConfirmSaleEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/confirm-sale", Handle).WithName("ConfirmSale").RequireAuthorization();

    private static async Task<Results<Ok<ConfirmSaleResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>, ProblemHttpResult>> Handle(
        Guid id,
        ClaimsPrincipal user,
        ICommandHandler<ConfirmSaleCommand, Result<ConfirmSaleResponse>> handler,
        CancellationToken cancellationToken)
    {
        var currentUserId = user.GetMemberId();
        if (currentUserId is null)
            return ProblemResults.Forbidden("Missing or invalid user identity in the token.");

        var result = await handler.HandleAsync(new ConfirmSaleCommand(id, currentUserId.Value), cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => ProblemResults.NotFound(result.Error!.Message),
            ErrorType.Forbidden => ProblemResults.Forbidden(result.Error.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}

