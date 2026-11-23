namespace CampusMarket.Features.Members.Login;

public sealed record LoginResponse(string Token, Guid MemberId, string Email);