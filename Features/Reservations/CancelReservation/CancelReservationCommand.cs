namespace CampusMarket.Features.Reservations.CancelReservation;

public sealed record CancelReservationCommand(Guid Id, Guid CurrentUserId);

