using CampusMarket.Domain.Listings;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

/// <summary>Scoped: one DbContext per request, so loaded aggregates are tracked until the unit of work commits.</summary>
public sealed class EfListingRepository(AppDbContext db) : IListingRepository
{
    public bool Add(Listing listing)
    {
        db.Listings.Add(listing);
        db.SaveChanges();
        return true;
    }

    public Listing? Get(Guid id) => db.Listings.Find(id);

    // Read-only snapshot for queries; handlers re-load by id (tracked) before changing anything.
    public IReadOnlyList<Listing> GetAll() => db.Listings.AsNoTracking().ToList();

    /// <summary>Unconditional overwrite. Handlers use <see cref="Common.IUnitOfWork"/> instead.</summary>
    public bool Update(Listing listing)
    {
        if (!db.Listings.AsNoTracking().Any(l => l.Id == listing.Id))
            return false;

        db.Listings.Update(listing);
        db.SaveChanges();
        return true;
    }

    public bool Delete(Guid id)
    {
        var listing = db.Listings.Find(id);
        if (listing is null)
            return false;

        db.Listings.Remove(listing);
        db.SaveChanges();
        return true;
    }
}
