---
name: integration-testing
description: Generates and maintains HTTP integration tests for the CampusMarket .NET API using WebApplicationFactory<Program> and a real in-memory SQLite database (one connection kept open for the whole test, a fresh database for every test, real HTTP calls). Every test asserts status code, response body AND database state, with Given_When_Then naming. Use this skill whenever the user asks for integration tests, endpoint tests, API tests, end-to-end tests of a slice, WebApplicationFactory or SQLite test setup, or wants to check that a Features/<UseCase> endpoint really works against the database, even if they do not say the word "integration".
---

# Integration testing (CampusMarket)

Generate integration tests that call the real API over HTTP and verify the real SQLite database.
Unit tests (handlers, domain, fakes) are NOT in scope: they belong to the `unit-testing` skill.

## 1. Discover before you write (never guess names)

Read these first and reuse the real names in everything you generate:

1. `Program.cs`: how endpoints are mapped, how DI is configured, whether `TimeProvider` is registered, whether the schema is created at startup, whether anything runs only in Development.
2. `Infrastructure/`: the real DbContext class (this skill writes `AppDbContext`, replace it with the real name) and its `DbSet` names.
3. Every use-case folder under `Features/`: HTTP verb, route, request and response records, and which status code each result type is mapped to (success, validation, not found, conflict).
4. `Domain/`: public factory methods or constructors that create VALID entities (used to arrange database state).
5. `tests/`: existing helpers (fake clock, builders). Reuse them, do not duplicate them.

## 2. Project and folder layout

A separate test project, so the unit-test coverage numbers stay clean:

```
tests/CampusMarket.IntegrationTests/
  CampusMarket.IntegrationTests.csproj
  Support/
    CampusMarketFactory.cs
    IntegrationTestBase.cs
    TestClock.cs                       (only if the app uses TimeProvider)
  Features/                            (mirrors the production Features/ folder)
    <UseCase>/<UseCase>EndpointTests.cs
```

- Add the project to the solution (`dotnet sln add`) and reference `../../CampusMarket.csproj`.
- Packages: `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, `FluentAssertions` pinned to `7.*` (Apache 2.0, never 8.x), `Microsoft.AspNetCore.Mvc.Testing` and `Microsoft.EntityFrameworkCore.Sqlite` with the same major version as the main project's target framework.
- Forbidden: mocking libraries, Testcontainers, a file-based SQLite database, shared databases.
- `WebApplicationFactory<Program>` needs a public `Program`. If it is not public, append `public partial class Program { }` at the end of `Program.cs` and mention it in your final report.

## 3. Support code (generate exactly this shape)

`Support/CampusMarketFactory.cs`: one factory = one SQLite connection = one database.

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CampusMarket.IntegrationTests.Support;

public sealed class CampusMarketFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public TestClock Clock { get; } = new(new DateTimeOffset(2026, 1, 15, 10, 0, 0, TimeSpan.Zero));

    public CampusMarketFactory() => _connection.Open(); // open for the whole lifetime, or the in-memory DB disappears

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            RemoveDbContextRegistrations(services);
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);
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
        if (disposing) _connection.Dispose();
    }

    // EF Core 9+ also registers IDbContextOptionsConfiguration<TContext>; if it is not removed,
    // the original provider stays configured and EF throws "multiple database providers".
    private static void RemoveDbContextRegistrations(IServiceCollection services)
    {
        var toRemove = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                (d.ServiceType.IsGenericType &&
                 d.ServiceType.GetGenericTypeDefinition().Name.StartsWith("IDbContextOptionsConfiguration") &&
                 d.ServiceType.GenericTypeArguments[0] == typeof(AppDbContext)))
            .ToList();

        foreach (var descriptor in toRemove) services.Remove(descriptor);
    }
}
```

`Support/TestClock.cs` (only if the app registers or uses `TimeProvider`):

```csharp
namespace CampusMarket.IntegrationTests.Support;

public sealed class TestClock(DateTimeOffset now) : TimeProvider
{
    private DateTimeOffset _now = now;
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan by) => _now += by;
}
```

`Support/IntegrationTestBase.cs`: xUnit creates a NEW instance of the test class for every test method, so a factory created in the constructor gives every test its own fresh database.

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace CampusMarket.IntegrationTests.Support;

public abstract class IntegrationTestBase : IDisposable
{
    protected CampusMarketFactory Factory { get; } = new();
    protected HttpClient Client { get; }

    protected IntegrationTestBase() => Client = Factory.CreateClient();

    // Arrange: put state in the database through the domain's own factories.
    protected async Task SeedAsync(params object[] entities)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AddRange(entities);
        await db.SaveChangesAsync();
    }

    // Assert: always read with a NEW scope (new DbContext), never one used by Arrange, to avoid stale tracked entities.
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
```

If `Program.cs` already creates the schema at startup, keep `EnsureCreated()` anyway (it is idempotent). If it seeds data outside Development, skip that seeding when the environment is `Testing`.

## 4. Rules for every test

1. One class per use case: `<UseCase>EndpointTests : IntegrationTestBase`, in `Features/<UseCase>/` (mirroring production).
2. Method name: `Given_<state>_When_<action>_Then_<expected>`, for example `Given_EmailAlreadyUsed_When_CreatingMember_Then_Returns409AndStoresNothing`.
3. Fresh database per test. Never use `IClassFixture`, `ICollectionFixture`, `static` mutable fields, `[Collection]`, or a shared factory. Do not disable xUnit parallelism: independence makes it safe.
4. Every test asserts all three: (a) status code, (b) response body, (c) database state.
    - Success: body deserialized into the slice's own response record with `ReadFromJsonAsync<T>()`; for 201 also check the `Location` header points to the created id; the database contains exactly the expected row.
    - Failure: body is the project's error payload (`ProblemDetails` unless the project uses another shape); the database proves nothing changed (same row count, or the existing row untouched).
5. Arrange with `SeedAsync` using the domain's factories. Use HTTP in Arrange only when the state cannot be created through the domain.
6. Act is exactly one real HTTP call through `Client`. Never call handlers or repositories directly.
7. Coverage per slice: at least one happy path and one failure for EVERY error status the route can return (see the project's route/error table). Several invalid inputs of the same kind use one `[Theory]`.
8. Arrange, Act, Assert separated by blank lines. No `if`, loops, `try/catch`, `Thread.Sleep` or `Task.Delay` inside tests.
9. Time-dependent behavior (48h reservation expiry, etc.) uses `Factory.Clock.Advance(...)`. Never `DateTime.Now` or `DateTime.UtcNow`.
10. Assert behavior (HTTP contract and stored data), not implementation details (no SQL strings, no internal class names, no call counts).
11. Tests must pass in any order, alone, and in parallel.
12. Never change production code to make a test pass (the only exception is `public partial class Program { }`). If an endpoint misbehaves, keep the correct assertion, let the test fail, and report it as a production finding.

## 5. Example of expected output (`Features/CreateMember/CreateMemberEndpointTests.cs`)

Names such as `CreateMemberRequest`, `MemberResponse`, `Member.Create` and `db.Members` are placeholders: use the real ones found in step 1.

```csharp
using System.Net;
using System.Net.Http.Json;
using CampusMarket.IntegrationTests.Support;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.IntegrationTests.Features.CreateMember;

public class CreateMemberEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Given_ValidMember_When_CreatingMember_Then_Returns201AndStoresMember()
    {
        var request = new CreateMemberRequest("Ana Pop", "ana@campus.ro");

        var response = await Client.PostAsJsonAsync("/api/members", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<MemberResponse>();
        body!.Email.Should().Be("ana@campus.ro");
        response.Headers.Location!.ToString().Should().EndWith($"/api/members/{body.Id}");
        var stored = await QueryDbAsync(db => db.Members.AsNoTracking().ToListAsync());
        stored.Should().ContainSingle().Which.Email.Should().Be("ana@campus.ro");
    }

    [Fact]
    public async Task Given_EmailAlreadyUsed_When_CreatingMember_Then_Returns409AndStoresNothingNew()
    {
        await SeedAsync(Member.Create("Existing", "ana@campus.ro"));
        var request = new CreateMemberRequest("Ana Pop", "ana@campus.ro");

        var response = await Client.PostAsJsonAsync("/api/members", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Status.Should().Be(409);
        var stored = await QueryDbAsync(db => db.Members.AsNoTracking().ToListAsync());
        stored.Should().ContainSingle().Which.Name.Should().Be("Existing");
    }

    [Theory]
    [InlineData("", "ana@campus.ro")]
    [InlineData("Ana Pop", "not-an-email")]
    public async Task Given_InvalidData_When_CreatingMember_Then_Returns400AndStoresNothing(string name, string email)
    {
        var request = new CreateMemberRequest(name, email);

        var response = await Client.PostAsJsonAsync("/api/members", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Status.Should().Be(400);
        var stored = await QueryDbAsync(db => db.Members.AsNoTracking().ToListAsync());
        stored.Should().BeEmpty();
    }
}
```

## 6. Verify before finishing

1. `dotnet build` succeeds with no warnings caused by the new project.
2. `dotnet test tests/CampusMarket.IntegrationTests` is green.
3. Run it a second time, then run two single tests with `--filter` to prove independence.
4. Final report: files created, a table with one row per slice (happy paths / failure tests), the test results, any production issue found, and a short "Skill gaps" list with everything you had to guess because this skill did not say it (the user uses it to improve the skill).
