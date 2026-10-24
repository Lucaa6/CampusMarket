using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.UpdateMember;

public sealed class UpdateMemberHandler : ICommandHandler<UpdateMemberCommand, Result<UpdateMemberResponse>>
{
    private readonly MemberDirectory _directory;

    public UpdateMemberHandler(MemberDirectory directory)
    {
        _directory = directory;
    }

    public Result<UpdateMemberResponse> Handle(UpdateMemberCommand command)
    {
        try
        {
            var member = _directory.ChangeProfile(command.Id, command.FirstName, command.LastName, command.Email);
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
