using CampusMarket.Domain.Reservations;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeReservationRepository : IReservationRepository
{
    private readonly Dictionary<Guid, Reservation> _items = new();

    public Task<bool> AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        if (_items.ContainsKey(reservation.Id))
            return Task.FromResult(false);

        _items[reservation.Id] = reservation;
        return Task.FromResult(true);
    }

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.GetValueOrDefault(id));

    public Task<IReadOnlyList<Reservation>> GetByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> items = _items.Values.Where(r => r.BuyerId == buyerId).ToList();
        return Task.FromResult(items);
    }

    public Task<IReadOnlyList<Reservation>> GetByListingIdAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> items = _items.Values.Where(r => r.ListingId == listingId).ToList();
        return Task.FromResult(items);
    }

    public Task<IReadOnlyList<Reservation>> GetByStatusAsync(ReservationStatus status, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> items = _items.Values.Where(r => r.Status == status).ToList();
        return Task.FromResult(items);
    }

    public Task<bool> UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        if (!_items.ContainsKey(reservation.Id))
            return Task.FromResult(false);

        _items[reservation.Id] = reservation;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Remove(id));

    // Test helper: seed a reservation directly, bypassing the Add duplicate guard.
    public void Seed(Reservation reservation) => _items[reservation.Id] = reservation;
}
