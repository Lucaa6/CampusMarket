using CampusMarket.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfReservationRepository : IReservationRepository
{
    private readonly AppDbContext _db;

    public EfReservationRepository(AppDbContext db) => _db = db;

    public async Task<bool> AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        if (await _db.Reservations.AnyAsync(r => r.Id == reservation.Id, cancellationToken))
            return false;

        await _db.Reservations.AddAsync(reservation, cancellationToken);
        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _db.Reservations.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetByBuyerIdAsync(
        Guid buyerId, CancellationToken cancellationToken = default)
    {
        // SQLite cannot ORDER BY DateTimeOffset; sort after materializing.
        return (await _db.Reservations
                .Where(r => r.BuyerId == buyerId)
                .ToListAsync(cancellationToken))
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public async Task<IReadOnlyList<Reservation>> GetByListingIdAsync(
        Guid listingId, CancellationToken cancellationToken = default)
    {
        return (await _db.Reservations
                .Where(r => r.ListingId == listingId)
                .ToListAsync(cancellationToken))
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public Task<IReadOnlyList<Reservation>> GetByStatusAsync(
        ReservationStatus status, CancellationToken cancellationToken = default)
    {
        return GetByStatusCoreAsync(status, cancellationToken);
    }

    private async Task<IReadOnlyList<Reservation>> GetByStatusCoreAsync(
        ReservationStatus status, CancellationToken cancellationToken)
    {
        return await _db.Reservations
            .Where(r => r.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(reservation).State == EntityState.Detached)
        {
            if (!await _db.Reservations.AnyAsync(r => r.Id == reservation.Id, cancellationToken))
                return false;

            _db.Reservations.Update(reservation);
        }

        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Reservations.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (existing is null)
            return false;

        _db.Reservations.Remove(existing);
        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }
}
