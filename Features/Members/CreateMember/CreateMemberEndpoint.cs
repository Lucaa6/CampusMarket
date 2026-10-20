using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.CreateMember;

public sealed record CreateMemberRequest(string FirstName, string LastName, string Email);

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

public static class CreateMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", Handle).WithName("CreateMember");

    private static Results<Created<CreateMemberResponse>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        CreateMemberRequest request,
        MemberDirectory directory)
    {
        try
        {
            var member = directory.Register(request.FirstName, request.LastName, request.Email);
            return TypedResults.Created($"/api/members/{member.Id}", CreateMemberResponse.From(member));
        }
        catch (ArgumentException ex)
        {
            return ProblemResults.Invalid(ex.Message);
        }
        catch (InvalidOperationException ex) // duplicate email / duplicate Id
        {
            return ProblemResults.Conflict(ex.Message);
        }
    }
}
