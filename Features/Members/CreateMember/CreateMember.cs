using CampusMarket.Common;
using CampusMarket.Domain.Members;

namespace CampusMarket.Features.Members.CreateMember;

public sealed record CreateMemberCommand(string? FirstName, string? LastName, string? Email);

public sealed record MemberResponse(Guid Id, string FirstName, string LastName, string Email, DateTimeOffset RegisteredAt);

public sealed class CreateMemberHandler(IMemberRepository members, TimeProvider clock)
    : IHandler<CreateMemberCommand, MemberResponse>
{
    public Result<MemberResponse> Handle(CreateMemberCommand command)
    {
        Member member;
        try
        {
            member = new Member(command.FirstName ?? "", command.LastName ?? "", command.Email ?? "", clock.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Error.Validation("member.invalid", ex.Message);
        }

        if (!members.Add(member))
            return Error.Validation("member.email_taken", "Email already used.");

        return new MemberResponse(member.Id, member.FirstName, member.LastName, member.Email, member.RegisteredAt);
    }
}

public static class CreateMemberEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/members", (CreateMemberCommand command, IHandler<CreateMemberCommand, MemberResponse> handler) =>
            handler.Handle(command).ToHttp(member => Results.Json(member, statusCode: StatusCodes.Status201Created)));
}
