using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace CampusMarket.Features.Shared;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Id-ul membrului autentificat, din tokenul JWT. Handler-ul implicit mapează claim-ul
    /// "sub" pe <see cref="ClaimTypes.NameIdentifier"/>; verificăm ambele ca să fim robuști.
    /// Returnează null dacă lipsește sau nu e un Guid valid.
    /// </summary>
    public static Guid? GetMemberId(this ClaimsPrincipal user)
    {
        var raw =
            user.FindFirstValue(ClaimTypes.NameIdentifier) ??
            user.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            user.FindFirstValue("sub");

        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
