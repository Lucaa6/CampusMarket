using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Infrastructure.Sqlite;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Tests.Infrastructure;

/// <summary>
/// Proba "Hard Rule"-ului la nivel de bază de date: chiar dacă tokenul Version ar fi ocolit,
/// indexul parțial unic pe Reservations(ListingId) WHERE Status = 'Active' garantează
/// o singură rezervare activă per anunț. Al doilea writer primește ConcurrencyConflictException
/// (pe care handlerul îl mapează la HTTP 409). Rulează pe SQLite real, in-memory.
/// </summary>
public sealed class ReserveListingConcurrencyTests : IDisposable
{
    private readonly SqliteConnection _connection;

    public ReserveListingConcurrencyTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var db = NewContext();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task Given_TwoActiveReservationsForSameListing_When_BothSaved_Then_SecondRaisesConcurrencyConflict()
    {
        var now = DateTimeOffset.UtcNow;

        var seller = new Member("Vanzator", "Test", "seller@campus.ro");
        var firstBuyer = new Member("Buyer", "Unu", "buyer1@campus.ro");
        var secondBuyer = new Member("Buyer", "Doi", "buyer2@campus.ro");
        var listing = new Listing(seller.Id, "Laptop", "Electronics",
            ListingCondition.Good, 24, new Money(1500m));
        listing.Publish();

        await using (var db = NewContext())
        {
            db.AddRange(seller, firstBuyer, secondBuyer, listing);
            await db.SaveChangesAsync();
        }

        // Primul câștigă cursa.
        await using (var db = NewContext())
        {
            var repo = new EfReservationRepository(db);
            await repo.AddAsync(new Reservation(firstBuyer.Id, listing.Id, now));
        }

        // Al doilea writer încearcă o rezervare activă pe același anunț -> respins de indexul unic.
        await using (var db = NewContext())
        {
            var repo = new EfReservationRepository(db);

            var secondAttempt = async () =>
                await repo.AddAsync(new Reservation(secondBuyer.Id, listing.Id, now));

            await secondAttempt.Should().ThrowAsync<ConcurrencyConflictException>();
        }

        // În baza de date rămâne exact o rezervare activă, cea a primului cumpărător.
        await using (var db = NewContext())
        {
            var active = await db.Reservations
                .AsNoTracking()
                .Where(r => r.ListingId == listing.Id && r.Status == ReservationStatus.Active)
                .ToListAsync();

            active.Should().ContainSingle()
                .Which.BuyerId.Should().Be(firstBuyer.Id);
        }
    }

    [Fact]
    public async Task Given_ListingVersionAdvancedByAnotherContext_When_StaleContextSaves_Then_RaisesConcurrencyConflict()
    {
        var seller = new Member("Vanzator", "Test", "seller2@campus.ro");
        var listing = new Listing(seller.Id, "Bicicleta", "Sport",
            ListingCondition.Good, 10, new Money(400m));
        listing.Publish();

        await using (var db = NewContext())
        {
            db.Add(seller);
            await db.SaveChangesAsync();
            await new EfListingRepository(db).AddAsync(listing);
        }

        // Două contexte încarcă același anunț cu aceeași Version (citire concurentă).
        await using var ctxA = NewContext();
        await using var ctxB = NewContext();

        var repoA = new EfListingRepository(ctxA);
        var repoB = new EfListingRepository(ctxB);

        var fromA = await repoA.GetByIdAsync(listing.Id);
        var fromB = await repoB.GetByIdAsync(listing.Id);

        fromA!.MarkAsReserved(Guid.NewGuid());
        fromB!.MarkAsReserved(Guid.NewGuid());

        // A salvează primul și incrementează Version.
        await repoA.UpdateAsync(fromA);

        // B are o Version învechită -> tokenul optimistic de concurență respinge scrierea.
        var staleSave = async () => await repoB.UpdateAsync(fromB);
        await staleSave.Should().ThrowAsync<ConcurrencyConflictException>();
    }

    private AppDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        return new AppDbContext(options);
    }

    public void Dispose() => _connection.Dispose();
}
