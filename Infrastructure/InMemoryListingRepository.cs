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

    public IReadOnlyList<Listing> GetAll(string? category = null, ListingStatus? status = null, string? searchTerm = null,ListingCondition? condition = null, int pageNumber = 1, int pageSize = 10)
    {
        var query = _listings.Values.AsEnumerable();
    
        if (!string.IsNullOrWhiteSpace(category)) 
            query = query.Where(l => l.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        
        if (status.HasValue) 
            query = query.Where(l => l.Status == status.Value);
        
        if (!string.IsNullOrWhiteSpace(searchTerm)) 
            query = query.Where(l => l.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        
        if (condition.HasValue)
            query = query.Where(l => l.Condition == condition.Value);

        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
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