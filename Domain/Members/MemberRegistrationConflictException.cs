namespace CampusMarket.Domain.Members;

/// <summary>Base exception for expected member-registration conflicts.</summary>
public abstract class MemberRegistrationConflictException : Exception
{
    protected MemberRegistrationConflictException(string message) : base(message) { }
}
