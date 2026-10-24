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

    public IReadOnlyList<Listing> GetAll() => _items.Values.ToList();

    public bool Update(Listing listing)
    {
        if (RejectUpdates || !_items.ContainsKey(listing.Id))
            return false;

        _items[listing.Id] = listing;
        return true;
    }

    public bool Delete(Guid id) => _items.Remove(id);
}
