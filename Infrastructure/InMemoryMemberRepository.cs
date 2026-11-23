using System.Collections.Concurrent;
using CampusMarket.Domain.Members;

namespace CampusMarket.Infrastructure;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly ConcurrentDictionary<Guid, Member> _members = new();

    public Task<bool> AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_members.TryAdd(member.Id, member));
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _members.TryGetValue(id, out var member);
        return Task.FromResult(member);
    }

    public Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Member> members = _members.Values.ToList();
        return Task.FromResult(members);
    }

    public Task<bool> UpdateAsync(Member member, CancellationToken cancellationToken = default)
    {
        if (!_members.ContainsKey(member.Id))
        {
            return Task.FromResult(false);
        }

        _members[member.Id] = member;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_members.TryRemove(id, out _));
    }
}
