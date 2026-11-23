using CampusMarket.Domain.Reservations;

namespace CampusMarket.Features.Listings.ReserveListing;

public sealed record ReserveListingResponse(
    Guid Id,
    Guid ListingId,
    Guid BuyerId,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    ReservationStatus Status)
{
    public static ReserveListingResponse From(Reservation r) =>
        new(r.Id, r.ListingId, r.BuyerId, r.CreatedAt, r.ExpiresAt, r.Status);
}

