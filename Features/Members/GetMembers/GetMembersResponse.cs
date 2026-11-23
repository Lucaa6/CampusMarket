using CampusMarket.Domain.Members;

namespace CampusMarket.Features.Members.GetMembers;

public sealed record GetMembersItem(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateTimeOffset RegisteredAt)
{
    public static GetMembersItem From(Member m) =>
        new(m.Id, m.FirstName, m.LastName, m.Email, m.RegisteredAt);
}

public sealed record GetMembersResponse(int Count, IReadOnlyList<GetMembersItem> Items);
