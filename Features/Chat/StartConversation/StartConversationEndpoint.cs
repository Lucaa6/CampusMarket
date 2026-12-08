using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusMarket.Features.Chat.StartConversation;

public static class StartConversationEndpoint
{
    // Frontend-ul apelează POST /listings/{listingId}/conversations (fără body).
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/listings/{listingId:guid}/conversations", Handle).WithName("StartConversation");

    private static async Task<Results<Ok<StartConversationResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, ProblemHttpResult>> Handle(
        Guid listingId,
        ClaimsPrincipal user,
        ICommandHandler<StartConversationCommand, Result<StartConversationResponse>> handler,
        CancellationToken cancellationToken)
    {
        var currentUserId = user.GetMemberId();
        if (currentUserId is null)
            return ProblemResults.Forbidden("Missing or invalid user identity in the token.");

        var result = await handler.HandleAsync(new StartConversationCommand(listingId, currentUserId.Value), cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => ProblemResults.NotFound(result.Error.Message),
            ErrorType.Forbidden => ProblemResults.Forbidden(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}
