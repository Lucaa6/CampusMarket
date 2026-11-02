using CampusMarket.Domain.Listings;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfListingRepository : IListingRepository
{
    private readonly AppDbContext _db;

    public EfListingRepository(AppDbContext db) => _db = db;

    public bool Add(Listing listing)
    {
        if (_db.Listings.Any(l => l.Id == listing.Id))
        {
            return false;
        }

        _db.Listings.Add(listing);
        _db.SaveChangesOrConflict();
        return true;
    }

    public Listing? GetById(Guid id)
    {
        return _db.Listings
            .Include(l => l.FavoritedBy)
            .FirstOrDefault(l => l.Id == id);
    }

    public IReadOnlyList<Listing> GetAll(string? category = null, ListingStatus? status = null, string? searchTerm = null,ListingCondition? condition = null, int pageNumber = 1, int pageSize = 10)
    {
        // The list view does not show favorites, so they are not loaded here.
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
        {
            query = query.Where(l => l.Condition == condition.Value);
        }

        // Skip/Take without an ORDER BY returns arbitrary pages; Id makes the order total.
        return query
            .OrderBy(l => l.Title)
            .ThenBy(l => l.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public bool Update(Listing listing)
    {
        if (_db.Entry(listing).State == EntityState.Detached)
        {
            if (!_db.Listings.Any(l => l.Id == listing.Id))
            {
                return false;
            }

            throw new InvalidOperationException(
                "This Listing instance was not loaded through the current repository scope.");
        }

        // The instance is tracked: SaveChanges persists the changes made through the
        // domain methods, including related aggregates tracked in the same scope.
        _db.SaveChangesOrConflict();
        return true;
    }

    public bool Delete(Guid id)
    {
        var existing = _db.Listings.Find(id);
        if (existing is null)
        {
            return false;
        }

        _db.Listings.Remove(existing);
        _db.SaveChangesOrConflict();
        return true;
    }
}