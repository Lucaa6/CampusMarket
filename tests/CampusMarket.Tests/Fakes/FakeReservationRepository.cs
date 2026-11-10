using CampusMarket.Domain.Reservations;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeReservationRepository : IReservationRepository
{
    private readonly Dictionary<Guid, Reservation> _items = new();

    public bool Add(Reservation reservation)
    {
        if (_items.ContainsKey(reservation.Id))
            return false;

        _items[reservation.Id] = reservation;
        return true;
    }

    public Reservation? GetById(Guid id) => _items.GetValueOrDefault(id);

    public IReadOnlyList<Reservation> GetByBuyerId(Guid buyerId) =>
        _items.Values.Where(r => r.BuyerId == buyerId).ToList();

    public IReadOnlyList<Reservation> GetByListingId(Guid listingId) =>
        _items.Values.Where(r => r.ListingId == listingId).ToList();

    public IReadOnlyList<Reservation> GetByStatus(ReservationStatus status) =>
        _items.Values.Where(r => r.Status == status).ToList();

    public bool Update(Reservation reservation)
    {
        if (!_items.ContainsKey(reservation.Id))
            return false;

        _items[reservation.Id] = reservation;
        return true;
    }

    public bool Delete(Guid id) => _items.Remove(id);

    // Test helper: seed a reservation directly, bypassing the Add duplicate guard.
    public void Seed(Reservation reservation) => _items[reservation.Id] = reservation;
}
