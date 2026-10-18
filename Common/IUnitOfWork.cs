using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;

namespace CampusMarket.Common;

/// <summary>
/// The aggregates a handler changed, each with the Version it was loaded at.
/// </summary>
public sealed class ChangeSet
{
    private readonly List<(Listing Entity, int ExpectedVersion)> _listings = new();
    private readonly List<(Member Entity, int ExpectedVersion)> _members = new();

    public IReadOnlyList<(Listing Entity, int ExpectedVersion)> Listings => _listings;
    public IReadOnlyList<(Member Entity, int ExpectedVersion)> Members => _members;

    public ChangeSet Update(Listing listing, int expectedVersion)
    {
        _listings.Add((listing, expectedVersion));
        return this;
    }

    public ChangeSet Update(Member member, int expectedVersion)
    {
        _members.Add((member, expectedVersion));
        return this;
    }
}

public interface IUnitOfWork
{
    /// <summary>
    /// Persists every change atomically. Returns false (and writes nothing) when any aggregate
    /// was modified by someone else since it was loaded, i.e. its stored Version differs.
    /// </summary>
    bool Commit(ChangeSet changes);
}
