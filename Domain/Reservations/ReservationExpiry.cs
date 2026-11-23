using CampusMarket.Domain.Listings;

namespace CampusMarket.Domain.Reservations;

public static class ReservationExpiry
{
    /// <summary>Expires every overdue reservation of <paramref name="listing"/> and returns how many were closed.</summary>
    public static int ExpireOverdue(Listing listing, IEnumerable<Reservation> reservations, DateTimeOffset currentTime)
    {
        ArgumentNullException.ThrowIfNull(listing);
        ArgumentNullException.ThrowIfNull(reservations);

        var overdue = reservations
            .Where(r => r.ListingId == listing.Id && r.IsOverdue(currentTime))
            .ToList();

        foreach (var reservation in overdue)
            reservation.Expire(listing, currentTime);

        return overdue.Count;
    }
}
