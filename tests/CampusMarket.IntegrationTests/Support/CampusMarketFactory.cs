using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using CampusMarket.Infrastructure.Sqlite;

namespace CampusMarket.IntegrationTests.Support;

public sealed class CampusMarketFactory : WebApplicationFactory<Program>
{
    // A uniquely named, shared in-memory SQLite database. Unlike "DataSource=:memory:"
    // (one private database tied to a single connection), a shared-cache named database
    // lets each request open its own connection against the same data. That is what the
    // reservation concurrency test needs: real parallel requests, each on its own
    // connection, instead of many requests fighting over one connection (which fails with
    // "SqliteConnection does not support nested transactions").
    private readonly string _connectionString =
        $"DataSource=campusmarket-tests-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";

    // The in-memory database exists only while at least one connection is open. This
    // keep-alive connection keeps it alive for the lifetime of the factory.
    private readonly SqliteConnection _keepAlive;

    public CampusMarketFactory()
    {
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = IntegrationTestBase.JwtSecret,
                ["Jwt:Issuer"] = IntegrationTestBase.JwtIssuer,
                ["Jwt:Audience"] = IntegrationTestBase.JwtAudience,
                ["Jwt:ExpiryMinutes"] = "60"
            }));

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            // Each DbContext opens its own connection to the shared named database.
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connectionString));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _keepAlive.Dispose();
    }
}