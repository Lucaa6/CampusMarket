using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CampusMarket.Features.Members.Login;

public sealed class LoginHandler(IMemberRepository members, IConfiguration config) : ICommandHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IMemberRepository _members = members;
    private readonly IConfiguration _config = config;

    public async Task<Result<LoginResponse>> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var member = (await _members.GetAllAsync(cancellationToken)).FirstOrDefault(m => m.Email == email);

        // Validare 1: Membrul există? / Validare 2: Parola (hash-ul) se potrivește?
        if (member is null || !BCrypt.Net.BCrypt.Verify(command.Password, member.PasswordHash))
        {
            return Result<LoginResponse>.Validation("Invalid email or password.");
        }

        var token = GenerateJwtToken(member);
        
        return Result<LoginResponse>.Success(new LoginResponse(token, member.Id, member.Email));
    }

    private string GenerateJwtToken(Member member)
    {
        var secretKey = _config["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is missing.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

        // Informațiile (Claims) pe care le înglobăm în Token
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, member.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, member.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiryMinutes = double.Parse(_config["Jwt:ExpiryMinutes"] ?? "60");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = credentials
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        
        return handler.WriteToken(token);
    }
}