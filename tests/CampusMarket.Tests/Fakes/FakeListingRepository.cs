using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeListingRepository : IListingRepository
{
    private readonly Dictionary<Guid, Listing> _items = new();

    public bool RejectAdds { get; set; }
    public bool RejectUpdates { get; set; }

    // When set, the next Update simulates losing a concurrency race (stale Version / unique index).
    public bool ThrowConflictOnUpdate { get; set; }

    public Task<bool> AddAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        if (RejectAdds || _items.ContainsKey(listing.Id))
            return Task.FromResult(false);

        _items[listing.Id] = listing;
        return Task.FromResult(true);
    }

    public Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.GetValueOrDefault(id));

    public Task<IReadOnlyList<Listing>> GetAllAsync(
        string? category = null,
        ListingStatus? status = null,
        string? searchTerm = null,
        ListingCondition? condition = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Listing> page = _items.Values
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(page);
    }

    public Task<bool> UpdateAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        if (ThrowConflictOnUpdate)
            throw new ConcurrencyConflictException();

        if (RejectUpdates || !_items.ContainsKey(listing.Id))
            return Task.FromResult(false);

        _items[listing.Id] = listing;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Remove(id));

    public Task<IReadOnlyList<Listing>> GetFavoritesByMemberAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Listing> favorites = _items.Values
            .Where(l => l.FavoritedBy.Any(f => f.MemberId == memberId))
            .OrderByDescending(l => l.FavoritedBy
                .Where(f => f.MemberId == memberId)
                .Max(f => f.AddedAt))
            .ThenBy(l => l.Id)
            .ToList();

        return Task.FromResult(favorites);
    }
}
