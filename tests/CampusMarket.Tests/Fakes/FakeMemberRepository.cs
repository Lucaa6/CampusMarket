using CampusMarket.Domain.Common;
using CampusMarket.Domain.Members;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeMemberRepository : IMemberRepository
{
    private readonly Dictionary<Guid, Member> _items = new();

    public bool RejectAdds { get; set; }

    public Exception? AddException { get; set; }

    // When set, the next Update simulates losing a concurrency race.
    public bool ThrowConflictOnUpdate { get; set; }

    public Task<bool> AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (AddException is not null)
            return Task.FromException<bool>(AddException);

        if (RejectAdds || _items.ContainsKey(member.Id))
            return Task.FromResult(false);

        _items[member.Id] = member;
        return Task.FromResult(true);
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.GetValueOrDefault(id));

    public Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Member> members = _items.Values.ToList();
        return Task.FromResult(members);
    }

    public Task<bool> UpdateAsync(Member member, CancellationToken cancellationToken = default)
    {
        if (ThrowConflictOnUpdate)
            throw new ConcurrencyConflictException();

        if (!_items.ContainsKey(member.Id))
            return Task.FromResult(false);

        _items[member.Id] = member;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Remove(id));
}
