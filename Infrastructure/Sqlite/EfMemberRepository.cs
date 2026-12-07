using CampusMarket.Domain.Common;
using CampusMarket.Domain.Members;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfMemberRepository : IMemberRepository
{
    private readonly AppDbContext _db;

    public EfMemberRepository(AppDbContext db) => _db = db;

    public async Task<bool> AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        if (await _db.Members.AnyAsync(m => m.Id == member.Id, cancellationToken))
            return false;

        await _db.Members.AddAsync(member, cancellationToken);
        await SaveOrThrowDuplicateEmailAsync(member, cancellationToken);
        return true;
    }

    public async Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = _db.Members
            .Include(m => m.Reservations)
            .Include(m => m.FavoriteListings)
            .AsSplitQuery();

        // EF Core 11 throws DbQueryConcurrencyException if concurrent writes occur between
        // split-query statements. A short read transaction gives SQLite a consistent snapshot
        // across all three SELECTs while avoiding a Cartesian join.
        if (_db.Database.CurrentTransaction is not null)
            return await query.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var member = await query.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return member;
    }

    public async Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // Callers (GetMembers, Login, MemberDirectory) only read scalar member fields.
        // Omitting unused collection includes avoids EF Core 11 split-query concurrency failures
        // and eliminates two unnecessary full-table queries on every login/registration check.
        return await _db.Members.ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Member member, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(member).State == EntityState.Detached)
        {
            if (!await _db.Members.AnyAsync(m => m.Id == member.Id, cancellationToken))
                return false;

            throw new InvalidOperationException(
                "This Member instance was not loaded through the current repository scope.");
        }

        await SaveOrThrowDuplicateEmailAsync(member, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Members.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (existing is null)
            return false;

        _db.Members.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // The unique index remains the final guard if concurrent requests pass the email pre-check.
    private async Task SaveOrThrowDuplicateEmailAsync(Member member, CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesOrConflictAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException ex) when (ex.IsUniqueConstraintViolation("Members.Email"))
        {
            throw new DuplicateEmailException(member.Email);
        }
    }
}
