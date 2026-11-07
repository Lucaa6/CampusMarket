namespace CampusMarket.Features.Members.CreateMember;

public sealed record CreateMemberCommand(string FirstName, string LastName, string Email, string Password);
