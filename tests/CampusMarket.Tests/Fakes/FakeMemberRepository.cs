using CampusMarket.Domain.Members;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeMemberRepository : IMemberRepository
{
    private readonly Dictionary<Guid, Member> _items = new();

    public bool RejectAdds { get; set; }

    public bool Add(Member member)
    {
        if (RejectAdds || _items.ContainsKey(member.Id))
            return false;

        _items[member.Id] = member;
        return true;
    }

    public Member? GetById(Guid id) => _items.GetValueOrDefault(id);

    public IReadOnlyList<Member> GetAll() => _items.Values.ToList();

    public bool Update(Member member)
    {
        if (!_items.ContainsKey(member.Id))
            return false;

        _items[member.Id] = member;
        return true;
    }

    public bool Delete(Guid id) => _items.Remove(id);
}
