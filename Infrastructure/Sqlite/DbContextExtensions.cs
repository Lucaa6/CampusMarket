using CampusMarket.Domain.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

internal static class DbContextExtensions
{
    // Standard SQLite C API result codes (decoupled from SQLitePCLRaw 3.0 internals).
    private const int SqliteConstraintError = 19;     // SQLITE_CONSTRAINT: unique / primary key / foreign key / not null
    private const int SqliteConstraintUnique = 2067;  // SQLITE_CONSTRAINT_UNIQUE

    public static SqliteException? TryGetSqliteException(this Exception? ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current is SqliteException sqliteException)
                return sqliteException;
        }

        return null;
    }

    public static bool IsConstraintViolation(this DbUpdateException ex) =>
        ex.TryGetSqliteException() is { SqliteErrorCode: SqliteConstraintError };

    public static bool IsUniqueConstraintViolation(this Exception ex, string? target = null)
    {
        var sqlite = ex.TryGetSqliteException();
        if (sqlite is not { SqliteErrorCode: SqliteConstraintError, SqliteExtendedErrorCode: SqliteConstraintUnique })
            return false;

        return target is null
            || sqlite.Message.Contains(target, StringComparison.OrdinalIgnoreCase);
    }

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
