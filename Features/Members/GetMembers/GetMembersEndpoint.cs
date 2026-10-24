using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Members.GetMembers;

public static class GetMembersEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetMembers");

    private static Ok<GetMembersResponse> Handle(
        [AsParameters] GetMembersRequest request,
        IQueryHandler<GetMembersQuery, Result<GetMembersResponse>> handler)
    {
        var result = handler.Handle(new GetMembersQuery(request.Email));
        return TypedResults.Ok(result.Value!);
    }
}
