using CampusMarket.Domain.Members;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfMemberRepository : IMemberRepository
{
    private readonly AppDbContext _db;

    public EfMemberRepository(AppDbContext db) => _db = db;

    public bool Add(Member member)
    {
        if (_db.Members.Any(m => m.Id == member.Id))
        {
            return false;
        }

        _db.Members.Add(member);
        _db.SaveChanges();
        return true;
    }

    public Member? GetById(Guid id)
    {
        return _db.Members
            .Include(m => m.Reservations)
            .Include(m => m.FavoriteListings)
            .AsSplitQuery()
            .FirstOrDefault(m => m.Id == id);
    }

    public IReadOnlyList<Member> GetAll()
    {
        return _db.Members
            .Include(m => m.Reservations)
            .Include(m => m.FavoriteListings)
            .AsSplitQuery()
            .ToList();
    }

    public bool Update(Member member)
    {
        if (_db.Entry(member).State == EntityState.Detached)
        {
            if (!_db.Members.Any(m => m.Id == member.Id))
            {
                return false;
            }

            throw new InvalidOperationException(
                "This Member instance was not loaded through the current repository scope.");
        }

        // New reservations and favorites added through private fields are discovered
        // by change detection and inserted; changed scalars become UPDATEs.
        _db.SaveChanges();
        return true;
    }

    public bool Delete(Guid id)
    {
        var existing = _db.Members.Find(id);
        if (existing is null)
        {
            return false;
        }

        _db.Members.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}