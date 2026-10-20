
using System.Collections.Concurrent;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryListingRepository : IListingRepository
{
    private readonly ConcurrentDictionary<Guid, Listing> _listings = new();

    public bool Add(Listing listing)
    {
        return _listings.TryAdd(listing.Id, listing);
    }

    public Listing? GetById(Guid id)
    {
        _listings.TryGetValue(id, out var listing);
        return listing;
        
    }
    

    public IReadOnlyList<Listing> GetAll()
    {
        return _listings.Values.ToList();
    }


    public bool Update(Listing listing)
    {
        if (!_listings.ContainsKey(listing.Id))
        {
            return false;
        }
        
        _listings[listing.Id] = listing;
        return true;
    }

    public bool Delete(Guid id)
    {
        return _listings.TryRemove(id, out _);
    }
}