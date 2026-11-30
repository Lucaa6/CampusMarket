namespace CampusMarket.Features.Members.UpdateMember;

public sealed record UpdateMemberCommand(Guid Id, string FirstName, string LastName, string Email, string? Password = null);
