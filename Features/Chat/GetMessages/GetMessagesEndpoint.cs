using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusMarket.Features.Chat.GetMessages;

public static class GetMessagesEndpoint
{
    private const int DefaultPageSize = 50;
    private const int MaxPageSize = 100;

    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/conversations/{id:guid}/messages", Handle).WithName("GetMessages");

    private static async Task<Results<Ok<GetMessagesResponse>, NotFound<ProblemDetails>, BadRequest<ProblemDetails>, ProblemHttpResult>> Handle(
        Guid id,
        ClaimsPrincipal user,
        IQueryHandler<GetMessagesQuery, Result<GetMessagesResponse>> handler,
        CancellationToken cancellationToken,
        [FromQuery] int? pageSize = null,
        [FromQuery] DateTimeOffset? before = null)
    {
        var currentUserId = user.GetMemberId();
        if (currentUserId is null)
            return ProblemResults.Forbidden("Missing or invalid user identity in the token.");

        var size = pageSize ?? DefaultPageSize;
        if (size < 1 || size > MaxPageSize)
            return ProblemResults.Invalid($"pageSize must be between 1 and {MaxPageSize}.");

        var result = await handler.HandleAsync(new GetMessagesQuery(id, currentUserId.Value, size, before), cancellationToken);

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
