

using System.Collections.Concurrent;
using CampusMarket.Domain.Members;


namespace CampusMarket.Infrastructure;

public sealed class InMemoryMemberRepository:IMemberRepository
{
    private  readonly ConcurrentDictionary<Guid, Member> _members = new();

    public bool Add(Member member)
    {
        return _members.TryAdd(member.Id, member);
    }

    public Member? GetById(Guid id)
    {
        _members.TryGetValue(id, out var member);
        return member;
    }

    public IReadOnlyList<Member> GetAll()
    {
        return _members.Values.ToList();
    }

    public bool Update(Member member)
    {
        if (!_members.ContainsKey(member.Id))
        {
            return false;
        }
        _members[member.Id] = member;
        return true;
    }

    public bool Delete(Guid id)
    {
        return _members.TryRemove(id, out _);
    }
    
    
    
    
 
    
    
}