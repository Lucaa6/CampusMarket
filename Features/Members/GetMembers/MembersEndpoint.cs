using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.GetMembers;

public static class MembersEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetMembers");

    private static async Task<Results<Ok<GetMembersResponse>, BadRequest<ProblemDetails>>> Handle(
        [AsParameters] GetMembersRequest request,
        IQueryHandler<GetMembersQuery, Result<GetMembersResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetMembersQuery(request.Email), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.Invalid(result.Error!.Message);
    }
}
