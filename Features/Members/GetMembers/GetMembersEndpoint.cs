using CampusMarket.Domain.Members;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.GetMembers;

/// <summary>Optional filter: /api/members?email=ana@campus.ro</summary>
public sealed record GetMembersRequest(string? Email);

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

public static class GetMembersEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetMembers");

    private static Ok<GetMembersResponse> Handle(
        [AsParameters] GetMembersRequest request,
        IMemberRepository repository)
    {
        IEnumerable<Member> members = repository.GetAll();

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var email = request.Email.Trim();
            members = members.Where(m => m.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        var items = members
            .OrderBy(m => m.RegisteredAt)
            .Select(GetMembersItem.From)
            .ToList();

        return TypedResults.Ok(new GetMembersResponse(items.Count, items));
    }
}
