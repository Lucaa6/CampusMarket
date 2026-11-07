using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.ConfirmSale;

public static class ConfirmSaleEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/{id:guid}/confirm-sale", Handle).WithName("ConfirmSale").RequireAuthorization();

    private static Results<Ok<ConfirmSaleResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        Guid id,
        ICommandHandler<ConfirmSaleCommand, Result<ConfirmSaleResponse>> handler)
    {
        var result = handler.Handle(new ConfirmSaleCommand(id));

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

