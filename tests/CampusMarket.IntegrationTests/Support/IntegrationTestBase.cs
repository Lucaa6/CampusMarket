using CampusMarket.Infrastructure.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CampusMarket.IntegrationTests.Support;

public abstract class IntegrationTestBase : IDisposable
{
    internal const string JwtSecret = "integration-test-secret-key-at-least-32-bytes-long!";
    internal const string JwtIssuer = "CampusMarketIntegrationTests";
    internal const string JwtAudience = "CampusMarketIntegrationTestClient";

    protected CampusMarketFactory Factory { get; } = new();
    protected HttpClient Client { get; }

    protected IntegrationTestBase() => Client = Factory.CreateClient();

    protected void AuthenticateAs(Guid memberId)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: JwtIssuer,
            audience: JwtAudience,
            claims: new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, memberId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            },
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        Client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
    }

    protected async Task SeedAsync(params object[] entities)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AddRange(entities);
        await db.SaveChangesAsync();
    }

    protected async Task<T> QueryDbAsync<T>(Func<AppDbContext, Task<T>> query)
    {
        using var scope = Factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}