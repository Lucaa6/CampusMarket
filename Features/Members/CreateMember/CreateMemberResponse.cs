using CampusMarket.Domain.Members;

namespace CampusMarket.Features.Members.CreateMember;

public sealed record CreateMemberResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateTimeOffset RegisteredAt)
{
    public static CreateMemberResponse From(Member m) =>
        new(m.Id, m.FirstName, m.LastName, m.Email, m.RegisteredAt);
}
