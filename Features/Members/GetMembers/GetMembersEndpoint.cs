using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.GetMembers;

public static class GetMembersEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetMembers");

    private static Results<Ok<GetMembersResponse>, BadRequest<ProblemDetails>> Handle(
        [AsParameters] GetMembersRequest request,
        IQueryHandler<GetMembersQuery, Result<GetMembersResponse>> handler)
    {
        var result = handler.Handle(new GetMembersQuery(request.Email));

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.Invalid(result.Error!.Message);
    }
}
