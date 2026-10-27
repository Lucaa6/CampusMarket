using System.Net;
using System.Net.Http.Json;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.IntegrationTests.Support;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CampusMarket.IntegrationTests.Features.Listings;

public class CreateListingEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Given_ValidListingCommand_When_CreatingListing_Then_Returns201AndStoresListing()
    {
        var member = new Member("Ion", "Popescu", "ion@campus.ro", null);
        await SeedAsync(member);

        var command = new CreateListingCommand(
            SellerId: member.Id,
            Title: "Manual de PSI",
            Category: "Carti",
            Condition: ListingCondition.Good, // Sau ce valoare ai în enum
            AgeInMonths: 12,
            Price: 45.00m,
            Currency: "RON"
        );

        var response = await Client.PostAsJsonAsync("/api/listings", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var stored = await QueryDbAsync(db => db.Listings.AsNoTracking().ToListAsync());
        stored.Should().ContainSingle().Which.Title.Should().Be("Manual de PSI");
    }

    [Fact]
    public async Task Given_InvalidPrice_When_CreatingListing_Then_Returns400AndStoresNothing()
    {
        var member = new Member("Ion", "Popescu", "ion2@campus.ro", null);
        await SeedAsync(member);

        var command = new CreateListingCommand(
            SellerId: member.Id,
            Title: "Manual de PSI",
            Category: "Carti",
            Condition: ListingCondition.Good,
            AgeInMonths: 12,
            Price: -10.00m, // Preț invalid (negativ)
            Currency: "RON"
        );

        var response = await Client.PostAsJsonAsync("/api/listings", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var stored = await QueryDbAsync(db => db.Listings.AsNoTracking().ToListAsync());
        stored.Should().BeEmpty();
    }
}