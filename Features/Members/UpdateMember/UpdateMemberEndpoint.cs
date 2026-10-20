using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.UpdateMember;

public sealed record UpdateMemberRequest(string FirstName, string LastName, string Email);

public sealed record UpdateMemberResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateTimeOffset RegisteredAt)
{
    public static UpdateMemberResponse From(Member m) =>
        new(m.Id, m.FirstName, m.LastName, m.Email, m.RegisteredAt);
}

public static class UpdateMemberEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPut("/{id:guid}", Handle).WithName("UpdateMember");

    private static Results<Ok<UpdateMemberResponse>, NotFound, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        Guid id,
        UpdateMemberRequest request,
        MemberDirectory directory)
    {
        try
        {
            var member = directory.ChangeProfile(id, request.FirstName, request.LastName, request.Email);

            return member is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(UpdateMemberResponse.From(member));
        }
        catch (ArgumentException ex)
        {
            return ProblemResults.Invalid(ex.Message);
        }
        catch (InvalidOperationException ex) // email used by another member
        {
            return ProblemResults.Conflict(ex.Message);
        }
    }
}
