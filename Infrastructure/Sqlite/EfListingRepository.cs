using CampusMarket.Domain.Listings;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfListingRepository : IListingRepository
{
    private readonly AppDbContext _db;

    public EfListingRepository(AppDbContext db) => _db = db;

    public async Task<bool> AddAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        if (await _db.Listings.AnyAsync(l => l.Id == listing.Id, cancellationToken))
            return false;

        await _db.Listings.AddAsync(listing, cancellationToken);
        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }

    public Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _db.Listings
            .Include(l => l.FavoritedBy)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> GetAllAsync(
        string? category = null,
        ListingStatus? status = null,
        string? searchTerm = null,
        ListingCondition? condition = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Listings.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalized = category.Trim().ToLower();
            query = query.Where(l => l.Category.ToLower() == normalized);
        }

        if (status.HasValue)
            query = query.Where(l => l.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(l => l.Title.Contains(searchTerm));

        if (condition.HasValue)
            query = query.Where(l => l.Condition == condition.Value);

        return await query
            .OrderBy(l => l.Title)
            .ThenBy(l => l.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(listing).State == EntityState.Detached)
        {
            if (!await _db.Listings.AnyAsync(l => l.Id == listing.Id, cancellationToken))
                return false;

            throw new InvalidOperationException(
                "This Listing instance was not loaded through the current repository scope.");
        }

        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        if (existing is null)
            return false;

        _db.Listings.Remove(existing);
        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Listing>> GetFavoritesByMemberAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        // SQLite cannot ORDER BY / aggregate (Max) on DateTimeOffset, so filter and include
        // on the server, then order newest favorite first in memory (same approach as
        // EfReservationRepository). FavoritedBy is included so the sort key is loaded.
        var listings = await _db.Listings
            .Include(l => l.FavoritedBy)
            .Where(l => l.FavoritedBy.Any(f => f.MemberId == memberId))
            .ToListAsync(cancellationToken);

        return listings
            .OrderByDescending(l => l.FavoritedBy
                .Where(f => f.MemberId == memberId)
                .Max(f => f.AddedAt))
            .ThenBy(l => l.Id)
            .ToList();
    }
}
