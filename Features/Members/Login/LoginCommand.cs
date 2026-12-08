using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.Login;

public sealed record LoginCommand(string Email, string Password);