using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Members.DeleteMember;

public static class DeleteMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteMember");

    private static Results<NoContent, NotFound> Handle(
        Guid id,
        ICommandHandler<DeleteMemberCommand, Result> handler)
    {
        var result = handler.Handle(new DeleteMemberCommand(id));

        return result.IsSuccess
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}
