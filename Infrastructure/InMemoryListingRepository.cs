using System.Collections.Concurrent;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryListingRepository : IListingRepository
{
    private readonly ConcurrentDictionary<Guid, Listing> _listings = new();

    public Task<bool> AddAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_listings.TryAdd(listing.Id, listing));
    }

    public Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _listings.TryGetValue(id, out var listing);
        return Task.FromResult(listing);
    }

    public Task<IReadOnlyList<Listing>> GetAllAsync(
        string? category = null,
        ListingStatus? status = null,
        string? searchTerm = null,
        ListingCondition? condition = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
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

        IReadOnlyList<Listing> page = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(page);
    }

    public Task<bool> UpdateAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        if (!_listings.ContainsKey(listing.Id))
        {
            return Task.FromResult(false);
        }

        _listings[listing.Id] = listing;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_listings.TryRemove(id, out _));
    }

    public Task<IReadOnlyList<Listing>> GetFavoritesByMemberAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Listing> favorites = _listings.Values
            .Where(l => l.FavoritedBy.Any(f => f.MemberId == memberId))
            .OrderByDescending(l => l.FavoritedBy
                .Where(f => f.MemberId == memberId)
                .Max(f => f.AddedAt))
            .ThenBy(l => l.Id)
            .ToList();
        return Task.FromResult(favorites);
    }
}
