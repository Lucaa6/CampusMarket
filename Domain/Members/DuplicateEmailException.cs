namespace CampusMarket.Domain.Members;

public sealed class DuplicateEmailException : InvalidOperationException
{
    public DuplicateEmailException(string email)
        : base($"A member with email '{email}' already exists.")
    {
    }
}
