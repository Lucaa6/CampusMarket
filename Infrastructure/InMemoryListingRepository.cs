using CampusMarket.Domain.Listings;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryListingRepository(InMemoryStore store) : IListingRepository
{
    public bool Add(Listing listing)
    {
        lock (store.Gate)
            return store.Listings.TryAdd(listing.Id, listing.Clone());
    }

    public Listing? Get(Guid id)
    {
        lock (store.Gate)
            return store.Listings.TryGetValue(id, out var listing) ? listing.Clone() : null;
    }

    public IReadOnlyList<Listing> GetAll()
    {
        lock (store.Gate)
            return store.Listings.Values.Select(l => l.Clone()).ToList();
    }

    /// <summary>Unconditional overwrite. Handlers use <see cref="Common.IUnitOfWork"/> instead.</summary>
    public bool Update(Listing listing)
    {
        lock (store.Gate)
        {
            if (!store.Listings.ContainsKey(listing.Id))
                return false;

            store.Listings[listing.Id] = listing.Clone();
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (store.Gate)
            return store.Listings.Remove(id);
    }
}
