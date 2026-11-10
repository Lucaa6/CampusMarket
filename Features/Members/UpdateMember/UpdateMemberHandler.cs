using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.UpdateMember;

public sealed class UpdateMemberHandler(MemberDirectory directory) : ICommandHandler<UpdateMemberCommand, Result<UpdateMemberResponse>>
{
    private readonly MemberDirectory _directory = directory;

    public async Task<Result<UpdateMemberResponse>> HandleAsync(UpdateMemberCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var member = await _directory.ChangeProfileAsync(
                command.Id, command.FirstName, command.LastName, command.Email, cancellationToken);
            if (member is null)
                return Result<UpdateMemberResponse>.NotFound("Member not found.");

            return Result<UpdateMemberResponse>.Success(UpdateMemberResponse.From(member));
        }
        catch (ArgumentException ex)
        {
            return Result<UpdateMemberResponse>.Validation(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<UpdateMemberResponse>.Conflict(ex.Message);
        }
    }
}
