using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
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
        AuthenticateAs(member.Id);

        // Folosim CreateListingRequest, exact cum asteapta endpoint-ul
        var cerereApi = new {
            sellerId = member.Id,
            title = "Manual de PSI",
            category = "Carti",
            condition = "Good", // <-- Trimitem ca text! Dacă API-ul e setat pe text, asta o rezolvă.
            ageInMonths = 12,
            price = 45.00m,
            currency = "RON"
        };

        var response = await Client.PostAsJsonAsync("/api/v1/listings", cerereApi);

        // Citim raspunsul in caz de eroare
        var errorDetails = await response.Content.ReadAsStringAsync();
        
        if (response.StatusCode != HttpStatusCode.Created)
        {
            throw new Exception($"\n========================\nTESTUL A PICAT!\nSTATUS CODE REAL: {(int)response.StatusCode} {response.StatusCode}\nMotivul de la API: {errorDetails}\n========================\n");
        }
        
        var stored = await QueryDbAsync(db => db.Listings.AsNoTracking().ToListAsync());
        stored.Should().ContainSingle().Which.Title.Should().Be("Manual de PSI");
    }

    [Fact]
    public async Task Given_InvalidPrice_When_CreatingListing_Then_Returns400AndStoresNothing()
    {
        var member = new Member("Ion", "Popescu", "ion2@campus.ro", null);
        await SeedAsync(member);
        AuthenticateAs(member.Id);

        // Folosim CreateListingRequest
        var cerereApi = new CreateListingRequest(
            SellerId: member.Id,
            Title: "Manual de PSI",
            Category: "Carti",
            Condition: ListingCondition.Good,
            AgeInMonths: 12,
            Price: -10.00m, // Preț invalid (negativ)
            Currency: "RON"
        );

        var response = await Client.PostAsJsonAsync("/api/v1/listings", cerereApi);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var stored = await QueryDbAsync(db => db.Listings.AsNoTracking().ToListAsync());
        stored.Should().BeEmpty();
    }
}