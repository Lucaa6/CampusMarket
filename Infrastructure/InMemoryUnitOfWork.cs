using CampusMarket.Common;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryUnitOfWork(InMemoryStore store) : IUnitOfWork
{
    public bool Commit(ChangeSet changes)
    {
        lock (store.Gate)
        {
            // Check every Version first, so a conflict on any aggregate leaves everything untouched.
            foreach (var (listing, expected) in changes.Listings)
                if (!store.Listings.TryGetValue(listing.Id, out var stored) || stored.Version != expected)
                    return false;

            foreach (var (member, expected) in changes.Members)
                if (!store.Members.TryGetValue(member.Id, out var stored) || stored.Version != expected)
                    return false;

            foreach (var (listing, _) in changes.Listings)
                store.Listings[listing.Id] = listing.Clone();

            foreach (var (member, _) in changes.Members)
                store.Members[member.Id] = member.Clone();

            return true;
        }
    }
}
