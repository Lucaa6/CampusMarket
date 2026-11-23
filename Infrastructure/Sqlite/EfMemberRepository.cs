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

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _db.Members
            .Include(m => m.Reservations)
            .Include(m => m.FavoriteListings)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Members
            .Include(m => m.Reservations)
            .Include(m => m.FavoriteListings)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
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
        catch (ConcurrencyConflictException ex) when (
            ex.InnerException?.InnerException?.Message.Contains("Members.Email") == true)
        {
            throw new DuplicateEmailException(member.Email);
        }
    }
}
