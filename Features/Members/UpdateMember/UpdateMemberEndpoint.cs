using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.UpdateMember;

public static class UpdateMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPut("/{id:guid}", Handle).WithName("UpdateMember").RequireAuthorization();

    private static async Task<Results<Ok<UpdateMemberResponse>, NotFound, BadRequest<ProblemDetails>, Conflict<ProblemDetails>>> Handle(
        Guid id,
        UpdateMemberRequest request,
        ICommandHandler<UpdateMemberCommand, Result<UpdateMemberResponse>> handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMemberCommand(id, request.FirstName, request.LastName, request.Email);
        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => TypedResults.NotFound(),
            ErrorType.Validation => ProblemResults.Invalid(result.Error.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}
