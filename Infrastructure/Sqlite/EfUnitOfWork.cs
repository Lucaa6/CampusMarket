using CampusMarket.Common;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfUnitOfWork(AppDbContext db) : IUnitOfWork
{
    public bool Commit(ChangeSet changes)
    {
        // The aggregates were loaded (and are tracked) through this same scoped DbContext.
        // Pinning the original Version makes the UPDATE ... WHERE Version = @expected check explicit.
        foreach (var (listing, expected) in changes.Listings)
            db.Entry(listing).Property(l => l.Version).OriginalValue = expected;

        foreach (var (member, expected) in changes.Members)
            db.Entry(member).Property(m => m.Version).OriginalValue = expected;

        try
        {
            // One SaveChanges = one transaction: a conflict on any row rolls everything back.
            db.SaveChanges();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Forget the stale entities so a later read in this scope sees the current rows.
            db.ChangeTracker.Clear();
            return false;
        }
    }
}
