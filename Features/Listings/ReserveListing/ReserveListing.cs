using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Reservations.ExpireReservations;

namespace CampusMarket.Features.Listings.ReserveListing;

public sealed record ReserveListingCommand(Guid ListingId, Guid BuyerId, int? ExpectedVersion);

/// <summary>ExpectedVersion is the Version the buyer saw when reading the listing (optional).</summary>
public sealed record ReserveListingBody(Guid BuyerId, int? ExpectedVersion);

public sealed record ReserveListingResponse(
    Guid ReservationId,
    Guid ListingId,
    Guid BuyerId,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    int ListingVersion);

public sealed class ReserveListingHandler(
    IListingRepository listings,
    IMemberRepository members,
    IUnitOfWork unitOfWork,
    ReservationExpiryService expiry,
    TimeProvider clock) : IHandler<ReserveListingCommand, ReserveListingResponse>
{
    public Result<ReserveListingResponse> Handle(ReserveListingCommand command)
    {
        var buyer = members.GetById(command.BuyerId);
        if (buyer is null)
            return Error.NotFound("member.not_found", "Buyer not found.");

        // An expired reservation must not keep the listing locked.
        expiry.ReleaseIfExpired(command.ListingId);

        var listing = listings.Get(command.ListingId);
        if (listing is null)
            return Error.NotFound("listing.not_found", "Listing not found.");

        if (command.ExpectedVersion is { } expected && expected != listing.Version)
            return Error.Conflict("listing.concurrency_conflict",
                "The listing changed since you loaded it (another buyer may have reserved it).");

        if (listing.SellerId == buyer.Id)
            return Error.Validation("listing.own_listing", "A seller cannot reserve their own listing.");

        switch (listing.Status)
        {
            case ListingStatus.Sold:
                return Error.Validation("listing.sold", "A sold listing cannot be reserved.");
            case ListingStatus.Draft:
                return Error.Validation("listing.not_active", "Only active listings can be reserved.");
            case ListingStatus.Reserved:
                return Error.Conflict("listing.already_reserved", "The listing is already reserved by another buyer.");
        }

        var now = clock.GetUtcNow();
        if (buyer.Reservations.Count(r => r.IsActive(now)) >= Member.MaxActiveReservations)
            return Error.Validation("member.too_many_reservations",
                $"A buyer can hold at most {Member.MaxActiveReservations} active reservations.");

        var listingVersion = listing.Version;
        var buyerVersion = buyer.Version;

        var reservation = buyer.ReserveListing(listing, now);

        if (!unitOfWork.Commit(new ChangeSet().Update(listing, listingVersion).Update(buyer, buyerVersion)))
            return Error.Conflict("listing.concurrency_conflict",
                "Another request changed this listing or buyer at the same time. Reload and retry.");

        return new ReserveListingResponse(
            reservation.Id, listing.Id, buyer.Id, reservation.CreatedAt, reservation.ExpiresAt, listing.Version);
    }
}

public static class ReserveListingEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/listings/{id:guid}/reserve",
            (Guid id, ReserveListingBody body, IHandler<ReserveListingCommand, ReserveListingResponse> handler) =>
                handler.Handle(new ReserveListingCommand(id, body.BuyerId, body.ExpectedVersion))
                    .ToHttp(r => Results.Json(r, statusCode: StatusCodes.Status201Created)));
}
