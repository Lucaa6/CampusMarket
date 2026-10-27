using CampusMarket.Infrastructure.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace CampusMarket.IntegrationTests.Support;

public abstract class IntegrationTestBase : IDisposable
{
    protected CampusMarketFactory Factory { get; } = new();
    protected HttpClient Client { get; }

    protected IntegrationTestBase() => Client = Factory.CreateClient();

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