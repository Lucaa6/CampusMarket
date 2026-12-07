using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.CreateListing;

public static class CreateListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", Handle).WithName("CreateListing").RequireAuthorization();
    
    private static async Task<Results<Created<CreateListingResponse>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>>> Handle(
        [FromBody] CreateListingRequest request, 
        [FromServices] ICommandHandler<CreateListingCommand, Result<CreateListingResponse>> handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateListingCommand(
            request.SellerId,
            request.Title,
            request.Category,
            request.Condition,
            request.AgeInMonths,
            request.Price,
            request.Currency,
            request.ImageUrl);

        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Created($"/api/v1/listings/{result.Value!.Id}", result.Value);

        return result.Error!.Type switch
        {
            ErrorType.Validation => ProblemResults.Invalid(result.Error.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}
