using System.Net;
using System.Net.Http.Json;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.IntegrationTests.Support;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CampusMarket.IntegrationTests.Features.Members;

public class CreateMemberEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Given_ValidMember_When_CreatingMember_Then_Returns201AndStoresMember()
    {
        var command = new CreateMemberCommand("Ana", "Pop", "ana@campus.ro", "Secret123!");

        var response = await Client.PostAsJsonAsync("/api/v1/members", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var stored = await QueryDbAsync(db => db.Members.AsNoTracking().ToListAsync());
        stored.Should().ContainSingle().Which.Email.Should().Be("ana@campus.ro");
    }

    [Fact]
    public async Task Given_EmailAlreadyUsed_When_CreatingMember_Then_Returns409AndStoresNothingNew()
    {
        var existingMember = new Member("Existing", "User", "ana@campus.ro", null);
        await SeedAsync(existingMember);

        var command = new CreateMemberCommand("Ana", "Pop", "ana@campus.ro", "Secret123!");

        var response = await Client.PostAsJsonAsync("/api/v1/members", command);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var stored = await QueryDbAsync(db => db.Members.AsNoTracking().ToListAsync());
        stored.Should().ContainSingle().Which.FirstName.Should().Be("Existing");
    }

    [Theory]
    [InlineData("", "Pop", "ana@campus.ro")]
    [InlineData("Ana", "Pop", "not-an-email")]
    public async Task Given_InvalidData_When_CreatingMember_Then_Returns400AndStoresNothing(string firstName, string lastName, string email)
    {
        var command = new CreateMemberCommand(firstName, lastName, email, "Secret123!");

        var response = await Client.PostAsJsonAsync("/api/v1/members", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var stored = await QueryDbAsync(db => db.Members.AsNoTracking().ToListAsync());
        stored.Should().BeEmpty();
    }
}
