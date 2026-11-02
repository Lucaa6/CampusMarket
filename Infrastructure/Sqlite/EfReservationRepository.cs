using CampusMarket.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfReservationRepository : IReservationRepository
{
    private readonly AppDbContext _db;

    public EfReservationRepository(AppDbContext db) => _db = db;

    public bool Add(Reservation reservation)
    {
        if (_db.Reservations.Any(r => r.Id == reservation.Id))
            return false;

        _db.Reservations.Add(reservation);
        _db.SaveChangesOrConflict();
        return true;
    }

    public Reservation? GetById(Guid id)
    {
        return _db.Reservations.FirstOrDefault(r => r.Id == id);
    }

    public IReadOnlyList<Reservation> GetByBuyerId(Guid buyerId)
    {
        // The SQLite provider cannot ORDER BY a DateTimeOffset column, so sort after loading.
        return _db.Reservations
            .Where(r => r.BuyerId == buyerId)
            .ToList()
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Reservation> GetByListingId(Guid listingId)
    {
        return _db.Reservations
            .Where(r => r.ListingId == listingId)
            .ToList()
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Reservation> GetByStatus(ReservationStatus status)
    {
        return _db.Reservations
            .Where(r => r.Status == status)
            .ToList();
    }

    public bool Update(Reservation reservation)
    {
        if (_db.Entry(reservation).State == EntityState.Detached)
        {
            if (!_db.Reservations.Any(r => r.Id == reservation.Id))
                return false;

            _db.Reservations.Update(reservation);
        }

        _db.SaveChangesOrConflict();
        return true;
    }

    public bool Delete(Guid id)
    {
        var existing = _db.Reservations.Find(id);
        if (existing is null)
            return false;

        _db.Reservations.Remove(existing);
        _db.SaveChangesOrConflict();
        return true;
    }
}

