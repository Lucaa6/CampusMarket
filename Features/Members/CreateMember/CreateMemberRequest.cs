namespace CampusMarket.Features.Members.CreateMember;

public sealed record CreateMemberRequest(string FirstName, string LastName, string Email , string Password);
