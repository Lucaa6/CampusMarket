using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.IntegrationTests.Support;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace CampusMarket.IntegrationTests.Features.Listings;

/// <summary>
/// Proba end-to-end a "Hard Rule"-ului: când mai mulți cumpărători lovesc
/// POST /reserve pe același anunț în același timp, un singur request câștigă,
/// restul primesc 409 Conflict, iar în baza de date rămâne exact o rezervare activă.
/// Validează cele două linii de apărare: tokenul de concurență Version + indexul
/// parțial unic pe Reservations(ListingId) WHERE Status = 'Active'.
/// </summary>
public class ReserveListingConcurrencyTests : IntegrationTestBase
{
    [Fact]
    public async Task Given_ManyBuyersReserveSameListingAtOnce_Then_OnlyOneSucceedsAndRestGet409()
    {
        const int buyerCount = 8;

        var seller = new Member("Vanzator", "Test", "seller@campus.ro");
        var listing = new Listing(seller.Id, "Laptop ThinkPad", "Electronics",
            ListingCondition.Good, 24, new Money(1500m));
        listing.Publish();

        var buyers = Enumerable.Range(0, buyerCount)
            .Select(i => new Member($"Buyer{i}", "Test", $"buyer{i}@campus.ro"))
            .ToList();

        await SeedAsync(new object[] { seller, listing }.Concat(buyers).ToArray());

        // Fiecare cumpărător are propriul client autentificat ca el însuși.
        var attempts = buyers.Select(async buyer =>
        {
            using var client = CreateClientFor(buyer.Id);
            return await client.PostAsJsonAsync(
                $"/api/v1/listings/{listing.Id}/reserve",
                new { buyerId = buyer.Id });
        });

        var responses = await Task.WhenAll(attempts);
        var statuses = responses.Select(r => r.StatusCode).ToList();

        // Exact un câștigător; toți ceilalți au fost respinși cu 409 Conflict.
        statuses.Count(s => s == HttpStatusCode.OK).Should().Be(1);
        statuses.Count(s => s == HttpStatusCode.Conflict).Should().Be(buyerCount - 1);

        // Starea persistată: un singur rând activ pentru acest anunț.
        var activeReservations = await QueryDbAsync(db => db.Reservations
            .AsNoTracking()
            .Where(r => r.ListingId == listing.Id && r.Status == ReservationStatus.Active)
            .ToListAsync());
        activeReservations.Should().ContainSingle();

        var storedListing = await QueryDbAsync(db => db.Listings
            .AsNoTracking()
            .SingleAsync(l => l.Id == listing.Id));
        storedListing.Status.Should().Be(ListingStatus.Reserved);
    }

    private HttpClient CreateClientFor(Guid memberId)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", BuildToken(memberId));
        return client;
    }

    private static string BuildToken(Guid memberId)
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

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
