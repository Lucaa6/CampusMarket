using CampusMarket.Domain.Reservations;

namespace CampusMarket.Features.Members.GetMyReservations;

public sealed record ReservationItem(
    Guid Id,
    Guid ListingId,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    ReservationStatus Status)
{
    public static ReservationItem From(Reservation r) =>
        new(r.Id, r.ListingId, r.CreatedAt, r.ExpiresAt, r.Status);
}

public sealed record GetMyReservationsResponse(int Count, IReadOnlyList<ReservationItem> Items);

