using System.Collections.Concurrent;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryReservationRepository : IReservationRepository
{
    private readonly ConcurrentDictionary<Guid, Reservation> _reservations = new();

    public bool Add(Reservation reservation)
    {
        return _reservations.TryAdd(reservation.Id, reservation);
    }

    public Reservation? GetById(Guid id)
    {
        _reservations.TryGetValue(id, out var reservation);
        return reservation;
    }

    public IReadOnlyList<Reservation> GetByBuyerId(Guid buyerId)
    {
        return _reservations.Values
            .Where(r => r.BuyerId == buyerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Reservation> GetByListingId(Guid listingId)
    {
        return _reservations.Values
            .Where(r => r.ListingId == listingId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Reservation> GetByStatus(ReservationStatus status)
    {
        return _reservations.Values.Where(r => r.Status == status).ToList();
    }

    public bool Update(Reservation reservation)
    {
        if (!_reservations.ContainsKey(reservation.Id))
        {
            return false;
        }

        _reservations[reservation.Id] = reservation;
        return true;
    }

    public bool Delete(Guid id)
    {
        return _reservations.TryRemove(id, out _);
    }
}

