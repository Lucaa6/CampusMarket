namespace CampusMarket.Domain.Members;

/// <summary>Raised when a member attempts to register or change to an e-mail address already in use.</summary>
public sealed class DuplicateEmailException : MemberRegistrationConflictException
{
    public DuplicateEmailException(string email)
        : base($"A member with email '{email}' already exists.")
    {
    }
}
