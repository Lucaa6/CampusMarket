using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusMarket.Features.Chat.SendMessage;

public static class SendMessageEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/conversations/{id:guid}/messages", Handle).WithName("SendMessage");

    private static async Task<Results<Ok<SendMessageResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, ProblemHttpResult>> Handle(
        Guid id,
        SendMessageRequest request,
        ClaimsPrincipal user,
        ICommandHandler<SendMessageCommand, Result<SendMessageResponse>> handler,
        CancellationToken cancellationToken)
    {
        var currentUserId = user.GetMemberId();
        if (currentUserId is null)
            return ProblemResults.Forbidden("Missing or invalid user identity in the token.");

        var result = await handler.HandleAsync(new SendMessageCommand(id, currentUserId.Value, request.Content), cancellationToken);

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
