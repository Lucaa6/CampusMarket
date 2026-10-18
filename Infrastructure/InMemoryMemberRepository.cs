using CampusMarket.Domain.Members;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryMemberRepository(InMemoryStore store) : IMemberRepository
{
    public bool Add(Member member)
    {
        lock (store.Gate)
        {
            if (store.Members.ContainsKey(member.Id) ||
                store.Members.Values.Any(m => m.Email == member.Email))
                return false;

            store.Members.Add(member.Id, member.Clone());
            return true;
        }
    }

    public Member? GetById(Guid id)
    {
        lock (store.Gate)
            return store.Members.TryGetValue(id, out var member) ? member.Clone() : null;
    }

    public IReadOnlyList<Member> GetAll()
    {
        lock (store.Gate)
            return store.Members.Values.Select(m => m.Clone()).ToList();
    }

    /// <summary>Unconditional overwrite. Handlers use <see cref="Common.IUnitOfWork"/> instead.</summary>
    public bool Update(Member member)
    {
        lock (store.Gate)
        {
            if (!store.Members.ContainsKey(member.Id))
                return false;

            store.Members[member.Id] = member.Clone();
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (store.Gate)
            return store.Members.Remove(id);
    }

    public Member? GetByReservationId(Guid reservationId)
    {
        lock (store.Gate)
            return store.Members.Values
                .FirstOrDefault(m => m.Reservations.Any(r => r.Id == reservationId))
                ?.Clone();
    }

    public Member? FindHolderOfActiveReservation(Guid listingId, DateTimeOffset currentTime)
    {
        lock (store.Gate)
            return store.Members.Values
                .FirstOrDefault(m => m.FindActiveReservationFor(listingId, currentTime) is not null)
                ?.Clone();
    }
}
