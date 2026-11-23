using System.Collections.Concurrent;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryReservationRepository : IReservationRepository
{
    private readonly ConcurrentDictionary<Guid, Reservation> _reservations = new();

    public Task<bool> AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_reservations.TryAdd(reservation.Id, reservation));
    }

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _reservations.TryGetValue(id, out var reservation);
        return Task.FromResult(reservation);
    }

    public Task<IReadOnlyList<Reservation>> GetByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> reservations = _reservations.Values
            .Where(r => r.BuyerId == buyerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
        return Task.FromResult(reservations);
    }

    public Task<IReadOnlyList<Reservation>> GetByListingIdAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> reservations = _reservations.Values
            .Where(r => r.ListingId == listingId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
        return Task.FromResult(reservations);
    }

    public Task<IReadOnlyList<Reservation>> GetByStatusAsync(ReservationStatus status, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> reservations = _reservations.Values.Where(r => r.Status == status).ToList();
        return Task.FromResult(reservations);
    }

    public Task<bool> UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        if (!_reservations.ContainsKey(reservation.Id))
        {
            return Task.FromResult(false);
        }

        _reservations[reservation.Id] = reservation;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_reservations.TryRemove(id, out _));
    }
}
