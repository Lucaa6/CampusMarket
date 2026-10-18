using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Features.Reservations.CancelReservation;

public sealed record CancelReservationCommand(Guid ReservationId, Guid BuyerId);

public sealed record CancelReservationBody(Guid BuyerId);

public sealed record CancelReservationResponse(Guid ReservationId, ReservationStatus Status, Guid ListingId, ListingStatus ListingStatus);

public sealed class CancelReservationHandler(
    IListingRepository listings,
    IMemberRepository members,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IHandler<CancelReservationCommand, CancelReservationResponse>
{
    public Result<CancelReservationResponse> Handle(CancelReservationCommand command)
    {
        var buyer = members.GetByReservationId(command.ReservationId);
        if (buyer is null)
            return Error.NotFound("reservation.not_found", "Reservation not found.");

        if (buyer.Id != command.BuyerId)
            return Error.Forbidden("reservation.not_owner", "Only the buyer can cancel this reservation.");

        var reservation = buyer.Reservations.First(r => r.Id == command.ReservationId);
        var now = clock.GetUtcNow();

        if (reservation.Status != ReservationStatus.Active)
            return Error.Validation("reservation.not_active", $"The reservation is already {reservation.Status}.");

        if (!reservation.IsActive(now))
            return Error.Validation("reservation.expired", "The reservation already expired.");

        var listing = listings.Get(reservation.ListingId);
        if (listing is null)
            return Error.NotFound("listing.not_found", "Listing not found.");

        var listingVersion = listing.Version;
        var buyerVersion = buyer.Version;

        buyer.CancelReservation(command.ReservationId, listing, now);

        if (!unitOfWork.Commit(new ChangeSet().Update(listing, listingVersion).Update(buyer, buyerVersion)))
            return Error.Conflict("reservation.concurrency_conflict",
                "Another request changed this reservation or listing at the same time. Reload and retry.");

        return new CancelReservationResponse(reservation.Id, ReservationStatus.Cancelled, listing.Id, listing.Status);
    }
}

public static class CancelReservationEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/reservations/{id:guid}/cancel",
            (Guid id, CancelReservationBody body, IHandler<CancelReservationCommand, CancelReservationResponse> handler) =>
                handler.Handle(new CancelReservationCommand(id, body.BuyerId)).ToHttp());
}
