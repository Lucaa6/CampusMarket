using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.CreateMember;

public sealed class CreateMemberHandler : ICommandHandler<CreateMemberCommand, Result<CreateMemberResponse>>
{
    private readonly MemberDirectory _directory;

    public CreateMemberHandler(MemberDirectory directory)
    {
        _directory = directory;
    }

    public Result<CreateMemberResponse> Handle(CreateMemberCommand command)
    {
        try
        {
            var member = _directory.Register(command.FirstName, command.LastName, command.Email);
            return Result<CreateMemberResponse>.Success(CreateMemberResponse.From(member));
        }
        catch (ArgumentException ex)
        {
            return Result<CreateMemberResponse>.Validation(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<CreateMemberResponse>.Conflict(ex.Message);
        }
    }
}
