using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;

namespace CampusMarket.Features.Listings.ConfirmSale;

public sealed record ConfirmSaleCommand(Guid ListingId, Guid SellerId);

public sealed record ConfirmSaleBody(Guid SellerId);

public sealed record ConfirmSaleResponse(Guid ListingId, ListingStatus Status, Guid BuyerId, Guid ReservationId, int ListingVersion);

public sealed class ConfirmSaleHandler(
    IListingRepository listings,
    IMemberRepository members,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IHandler<ConfirmSaleCommand, ConfirmSaleResponse>
{
    public Result<ConfirmSaleResponse> Handle(ConfirmSaleCommand command)
    {
        var listing = listings.Get(command.ListingId);
        if (listing is null)
            return Error.NotFound("listing.not_found", "Listing not found.");

        if (listing.SellerId != command.SellerId)
            return Error.Forbidden("listing.not_seller", "Only the seller can confirm the sale.");

        if (listing.Status != ListingStatus.Reserved)
            return Error.Validation("listing.not_reserved", "Only reserved listings can be marked as sold.");

        var now = clock.GetUtcNow();
        var buyer = members.FindHolderOfActiveReservation(listing.Id, now);
        if (buyer is null)
            return Error.Validation("reservation.expired", "The reservation expired, so the sale cannot be confirmed.");

        var listingVersion = listing.Version;
        var buyerVersion = buyer.Version;

        var reservation = buyer.ConfirmSaleOf(listing, now);

        if (!unitOfWork.Commit(new ChangeSet().Update(listing, listingVersion).Update(buyer, buyerVersion)))
            return Error.Conflict("listing.concurrency_conflict",
                "Another request changed this listing at the same time. Reload and retry.");

        return new ConfirmSaleResponse(listing.Id, listing.Status, buyer.Id, reservation.Id, listing.Version);
    }
}

public static class ConfirmSaleEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/listings/{id:guid}/confirm-sale",
            (Guid id, ConfirmSaleBody body, IHandler<ConfirmSaleCommand, ConfirmSaleResponse> handler) =>
                handler.Handle(new ConfirmSaleCommand(id, body.SellerId)).ToHttp());
}
