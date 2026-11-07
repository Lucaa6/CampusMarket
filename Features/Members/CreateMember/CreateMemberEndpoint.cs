using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.CreateMember;

public static class CreateMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", Handle).WithName("CreateMember");

    private static Results<Created<CreateMemberResponse>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        CreateMemberRequest request,
        ICommandHandler<CreateMemberCommand, Result<CreateMemberResponse>> handler)
    {
        var command = new CreateMemberCommand(request.FirstName, request.LastName, request.Email, request.Password);
        var result = handler.Handle(command);

        if (result.IsSuccess)
            return TypedResults.Created($"/api/v1/members/{result.Value!.Id}", result.Value);

        return result.Error!.Type switch
        {
            ErrorType.Validation => ProblemResults.Invalid(result.Error.Message),
            ErrorType.Conflict => ProblemResults.Conflict(result.Error.Message),
            _ => ProblemResults.Invalid(result.Error.Message)
        };
    }
}
