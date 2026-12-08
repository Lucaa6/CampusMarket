using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusMarket.Features.Chat.GetMyConversations;

public static class GetMyConversationsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/conversations", Handle).WithName("GetMyConversations");

    private static async Task<Results<Ok<GetMyConversationsResponse>, ProblemHttpResult>> Handle(
        ClaimsPrincipal user,
        IQueryHandler<GetMyConversationsQuery, Result<GetMyConversationsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var currentUserId = user.GetMemberId();
        if (currentUserId is null)
            return ProblemResults.Forbidden("Missing or invalid user identity in the token.");

        var result = await handler.HandleAsync(new GetMyConversationsQuery(currentUserId.Value), cancellationToken);

        return TypedResults.Ok(result.Value!);
    }
}
