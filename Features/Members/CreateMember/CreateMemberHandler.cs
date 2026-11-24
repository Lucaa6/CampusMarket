using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.CreateMember;

public sealed class CreateMemberHandler(MemberDirectory directory) : ICommandHandler<CreateMemberCommand, Result<CreateMemberResponse>>
{
    private readonly MemberDirectory _directory = directory;

    public async Task<Result<CreateMemberResponse>> HandleAsync(CreateMemberCommand command, CancellationToken cancellationToken)
    {
        try
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);
            var member = await _directory.RegisterAsync(
                command.FirstName, command.LastName, command.Email, passwordHash, cancellationToken);
            return Result<CreateMemberResponse>.Success(CreateMemberResponse.From(member));
        }
        catch (ArgumentException ex)
        {
            return Result<CreateMemberResponse>.Validation(ex.Message);
        }
        catch (MemberRegistrationConflictException ex)
        {
            return Result<CreateMemberResponse>.Conflict(ex.Message);
        }
    }
}
