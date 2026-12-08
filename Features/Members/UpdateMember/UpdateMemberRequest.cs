namespace CampusMarket.Features.Members.UpdateMember;

public sealed record UpdateMemberRequest(string FirstName, string LastName, string Email, string? Password = null);
