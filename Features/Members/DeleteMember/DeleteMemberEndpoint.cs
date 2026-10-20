using CampusMarket.Domain.Members;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Members.DeleteMember;

public static class DeleteMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteMember");

    private static Results<NoContent, NotFound> Handle(
        Guid id,
        IMemberRepository repository)
    {
        return repository.Delete(id)
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}
