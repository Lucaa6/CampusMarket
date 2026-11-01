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
        _db.SaveChanges();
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
        var query = _db.Listings.Include(l => l.FavoritedBy).AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(l => l.Category == category);

        if (status.HasValue)
            query = query.Where(l => l.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(l => l.Title.Contains(searchTerm));
        
        if (condition.HasValue)
        {
            query = query.Where(l => l.Condition == condition.Value);
        }

        return query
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
        _db.SaveChanges();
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
        _db.SaveChanges();
        return true;
    }
}