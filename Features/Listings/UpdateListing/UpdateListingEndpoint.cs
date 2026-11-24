using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.UpdateListing;

public static class UpdateListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPut("/{id:guid}", Handle).WithName("UpdateListing").RequireAuthorization();

    private static async Task<Results<Ok<UpdateListingResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>>> Handle(
        Guid id,
        UpdateListingRequest request,
        ICommandHandler<UpdateListingCommand, Result<UpdateListingResponse>> handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateListingCommand(
            id,
            request.Title,
            request.Category,
            request.Condition,
            request.AgeInMonths,
            request.Price,
            request.Currency);

        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => ProblemResults.NotFound(result.Error!.Message),
            ErrorType.Validation => ProblemResults.Invalid(result.Error.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}
