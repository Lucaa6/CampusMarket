using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Members.GetMemberById;

public static class GetMemberByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", Handle).WithName("GetMemberById");

    private static Results<Ok<GetMemberByIdResponse>, NotFound> Handle(
        Guid id,
        IQueryHandler<GetMemberByIdQuery, Result<GetMemberByIdResponse>> handler)
    {
        var result = handler.Handle(new GetMemberByIdQuery(id));

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : TypedResults.NotFound();
    }
}
