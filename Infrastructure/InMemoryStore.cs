using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;

namespace CampusMarket.Infrastructure;

/// <summary>
/// Shared in-memory "database". Stored instances are never mutated: repositories hand out clones
/// and the unit of work swaps in new versions, which is what makes the Version check meaningful.
/// </summary>
public sealed class InMemoryStore
{
    public object Gate { get; } = new();
    public Dictionary<Guid, Listing> Listings { get; } = new();
    public Dictionary<Guid, Member> Members { get; } = new();
}
