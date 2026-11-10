namespace CampusMarket.Features.Reservations.ExpireReservations;

/// <summary>How many overdue reservations this sweep closed.</summary>
public sealed record ExpireReservationsResponse(int ExpiredCount);
