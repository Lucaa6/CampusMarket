namespace CampusMarket.Features.Reservations.ExpireReservations;

/// <summary>
/// Sweeps every reservation whose 48h window has passed, closes it and releases its listing.
/// Carries no input: the current time comes from the injected <see cref="TimeProvider"/>.
/// </summary>
public sealed record ExpireReservationsCommand;
