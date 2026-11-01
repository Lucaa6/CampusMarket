using CampusMarket.Domain.Listings;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeListingRepository : IListingRepository
{
    private readonly Dictionary<Guid, Listing> _items = new();

    public bool RejectAdds { get; set; }
    public bool RejectUpdates { get; set; }

    public bool Add(Listing listing)
    {
        if (RejectAdds || _items.ContainsKey(listing.Id))
            return false;

        _items[listing.Id] = listing;
        return true;
    }

    public Listing? GetById(Guid id) => _items.GetValueOrDefault(id);

    public IReadOnlyList<Listing> GetAll(string? category = null, ListingStatus? status = null, string? searchTerm = null,ListingCondition? condition = null , int pageNumber = 1, int pageSize = 10)
    {
        return _items.Values
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public bool Update(Listing listing)
    {
        if (RejectUpdates || !_items.ContainsKey(listing.Id))
            return false;

        _items[listing.Id] = listing;
        return true;
    }

    public bool Delete(Guid id) => _items.Remove(id);
}
