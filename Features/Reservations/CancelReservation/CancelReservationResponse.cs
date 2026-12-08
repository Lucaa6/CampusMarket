using CampusMarket.Domain.Reservations;

namespace CampusMarket.Features.Reservations.CancelReservation;

public sealed record CancelReservationResponse(Guid Id, ReservationStatus Status)
{
    public static CancelReservationResponse From(Reservation r) => new(r.Id, r.Status);
}

