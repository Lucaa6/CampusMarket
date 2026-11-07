using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.DeleteMember;

public static class DeleteMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteMember").RequireAuthorization();

    private static Results<NoContent, NotFound<ProblemDetails>> Handle(
        Guid id,
        ICommandHandler<DeleteMemberCommand, Result> handler)
    {
        var result = handler.Handle(new DeleteMemberCommand(id));

        return result.IsSuccess
            ? TypedResults.NoContent()
            : ProblemResults.NotFound(result.Error!.Message);
    }
}
