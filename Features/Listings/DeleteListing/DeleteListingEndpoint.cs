using CampusMarket.Domain.Listings;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Listings.DeleteListing;

public static class DeleteListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapDelete("/{id:guid}", Handle).WithName("DeleteListing");

    private static Results<NoContent, NotFound> Handle(
        Guid id,
        IListingRepository repository)
    {
        return repository.Delete(id)
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}
