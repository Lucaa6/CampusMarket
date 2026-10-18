using CampusMarket.Common;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.GetListingById;

public sealed record GetListingByIdQuery(Guid ListingId);

public sealed class GetListingByIdHandler(IListingRepository listings) : IHandler<GetListingByIdQuery, ListingDto>
{
    public Result<ListingDto> Handle(GetListingByIdQuery query)
    {
        var listing = listings.Get(query.ListingId);
        return listing is null
            ? Error.NotFound("listing.not_found", "Listing not found.")
            : ListingDto.From(listing);
    }
}

public static class GetListingByIdEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/api/listings/{id:guid}",
            (Guid id, IHandler<GetListingByIdQuery, ListingDto> handler) =>
                handler.Handle(new GetListingByIdQuery(id)).ToHttp());
}
