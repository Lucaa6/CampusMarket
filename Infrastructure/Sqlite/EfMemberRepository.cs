using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfMemberRepository(AppDbContext db) : IMemberRepository
{
    public bool Add(Member member)
    {
        if (db.Members.AsNoTracking().Any(m => m.Email == member.Email))
            return false;

        db.Members.Add(member);
        try
        {
            db.SaveChanges();
            return true;
        }
        catch (DbUpdateException)
        {
            // Lost a race on the unique Email index.
            db.Entry(member).State = EntityState.Detached;
            return false;
        }
    }

    public Member? GetById(Guid id) =>
        db.Members.Include(m => m.Reservations).FirstOrDefault(m => m.Id == id);

    public IReadOnlyList<Member> GetAll() =>
        db.Members.AsNoTracking().Include(m => m.Reservations).ToList();

    /// <summary>Unconditional overwrite. Handlers use <see cref="Common.IUnitOfWork"/> instead.</summary>
    public bool Update(Member member)
    {
        if (!db.Members.AsNoTracking().Any(m => m.Id == member.Id))
            return false;

        db.Members.Update(member);
        db.SaveChanges();
        return true;
    }

    public bool Delete(Guid id)
    {
        var member = db.Members.Find(id);
        if (member is null)
            return false;

        db.Members.Remove(member);
        db.SaveChanges();
        return true;
    }

    public Member? GetByReservationId(Guid reservationId) =>
        db.Members.Include(m => m.Reservations)
            .FirstOrDefault(m => m.Reservations.Any(r => r.Id == reservationId));

    public Member? FindHolderOfActiveReservation(Guid listingId, DateTimeOffset currentTime) =>
        // Status and ListingId are filtered in SQL; the clock check runs in memory
        // because SQLite cannot compare DateTimeOffset values server-side.
        db.Members.Include(m => m.Reservations)
            .Where(m => m.Reservations.Any(r => r.ListingId == listingId && r.Status == ReservationStatus.Active))
            .AsEnumerable()
            .FirstOrDefault(m => m.FindActiveReservationFor(listingId, currentTime) is not null);
}
