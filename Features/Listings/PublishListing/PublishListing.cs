using CampusMarket.Common;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.PublishListing;

public sealed record PublishListingCommand(Guid ListingId, Guid SellerId);

public sealed record PublishListingBody(Guid SellerId);

public sealed class PublishListingHandler(IListingRepository listings, IUnitOfWork unitOfWork)
    : IHandler<PublishListingCommand, ListingDto>
{
    public Result<ListingDto> Handle(PublishListingCommand command)
    {
        var listing = listings.Get(command.ListingId);
        if (listing is null)
            return Error.NotFound("listing.not_found", "Listing not found.");

        if (listing.SellerId != command.SellerId)
            return Error.Forbidden("listing.not_seller", "Only the seller can publish this listing.");

        if (listing.Status != ListingStatus.Draft)
            return Error.Validation("listing.not_draft", "Only draft listings can be published.");

        var loadedVersion = listing.Version;
        listing.Publish();

        if (!unitOfWork.Commit(new ChangeSet().Update(listing, loadedVersion)))
            return Error.Conflict("listing.concurrency_conflict", "The listing was modified by someone else. Reload and retry.");

        return ListingDto.From(listing);
    }
}

public static class PublishListingEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/api/listings/{id:guid}/publish",
            (Guid id, PublishListingBody body, IHandler<PublishListingCommand, ListingDto> handler) =>
                handler.Handle(new PublishListingCommand(id, body.SellerId)).ToHttp());
}
