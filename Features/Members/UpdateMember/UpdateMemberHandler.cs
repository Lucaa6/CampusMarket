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
            string? passwordHash = null;
            if (!string.IsNullOrWhiteSpace(command.Password))
            {
                if (command.Password.Length < 6)
                    return Result<UpdateMemberResponse>.Validation("Password must be at least 6 characters long.");

                passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);
            }

            var member = await _directory.ChangeProfileAsync(
                command.Id, command.FirstName, command.LastName, command.Email, passwordHash, cancellationToken);
            if (member is null)
                return Result<UpdateMemberResponse>.NotFound("Member not found.");

            return Result<UpdateMemberResponse>.Success(UpdateMemberResponse.From(member));
        }
        catch (ArgumentException ex)
        {
            return Result<UpdateMemberResponse>.Validation(ex.Message);
        }
        catch (DuplicateEmailException ex)
        {
            return Result<UpdateMemberResponse>.Conflict(ex.Message);
        }
    }
}
