namespace CampusMarket.Domain.Members;

/// <summary>Raised when a member with the same identifier already exists.</summary>
public sealed class MemberAlreadyExistsException : MemberRegistrationConflictException
{
    public MemberAlreadyExistsException()
        : base("A member with this Id already exists.")
    {
    }
}
