using CampusMarket.Domain.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

internal static class DbContextExtensions
{
    private const int SqliteConstraintError = 19; // SQLITE_CONSTRAINT: unique / foreign key / not null

    public static bool IsConstraintViolation(this DbUpdateException ex) =>
        ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintError };

    /// <summary>
    /// SaveChanges that reports a lost race (stale Version, unique index such as "one active
    /// reservation per listing") as <see cref="ConcurrencyConflictException"/> instead of an EF exception.
    /// </summary>
    public static void SaveChangesOrConflict(this DbContext db)
    {
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(ex);
        }
        catch (DbUpdateException ex) when (ex.IsConstraintViolation())
        {
            throw new ConcurrencyConflictException(ex);
        }
    }
    public static async Task SaveChangesOrConflictAsync(
        this DbContext db,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(ex);
        }
        catch (DbUpdateException ex) when (ex.IsConstraintViolation())
        {
            throw new ConcurrencyConflictException(ex);
        }
    }

}
