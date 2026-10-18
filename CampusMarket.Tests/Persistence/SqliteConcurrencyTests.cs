using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Features.Reservations.ExpireReservations;
using CampusMarket.Infrastructure.Sqlite;
using CampusMarket.Tests.Support;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Tests.Persistence;

/// <summary>
/// Runs against real SQLite (in memory). Two DbContexts on one open connection stand in for two requests.
/// </summary>
public sealed class SqliteConcurrencyTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly FakeClock _clock = new(new DateTimeOffset(2026, 10, 18, 9, 0, 0, TimeSpan.Zero));

    public SqliteConcurrencyTests()
    {
        _connection.Open();
        using var db = NewContext();
        db.Database.EnsureCreated();
    }

    public void Dispose() => _connection.Dispose();

    private AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);

    private ReserveListingHandler NewReserveHandler(AppDbContext db)
    {
        var listings = new EfListingRepository(db);
        var members = new EfMemberRepository(db);
        var uow = new EfUnitOfWork(db);
        return new ReserveListingHandler(listings, members, uow, new ReservationExpiryService(listings, members, uow, _clock), _clock);
    }

    private (Member Seller, Member Buyer1, Member Buyer2, Listing Listing) Seed()
    {
        using var db = NewContext();
        var members = new EfMemberRepository(db);
        var seller = new Member("S", "S", $"s{Guid.NewGuid():N}@x.ro", _clock.GetUtcNow());
        var buyer1 = new Member("A", "A", $"a{Guid.NewGuid():N}@x.ro", _clock.GetUtcNow());
        var buyer2 = new Member("B", "B", $"b{Guid.NewGuid():N}@x.ro", _clock.GetUtcNow());
        members.Add(seller);
        members.Add(buyer1);
        members.Add(buyer2);

        var listing = new Listing(seller.Id, "Item", "Books", ListingCondition.Good, 3, new Money(50), _clock.GetUtcNow());
        listing.Publish();
        new EfListingRepository(db).Add(listing);

        return (seller, buyer1, buyer2, listing);
    }

    [Fact]
    public void Two_requests_that_loaded_the_same_version_one_commit_wins_and_the_other_is_rejected()
    {
        var (_, buyer1, buyer2, seeded) = Seed();

        using var dbA = NewContext();
        using var dbB = NewContext();
        var listingA = new EfListingRepository(dbA).Get(seeded.Id)!;
        var listingB = new EfListingRepository(dbB).Get(seeded.Id)!;
        var versionA = listingA.Version;
        var versionB = listingB.Version;

        listingA.MarkAsReserved(buyer1.Id);
        listingB.MarkAsReserved(buyer2.Id);

        Assert.True(new EfUnitOfWork(dbA).Commit(new ChangeSet().Update(listingA, versionA)));
        Assert.False(new EfUnitOfWork(dbB).Commit(new ChangeSet().Update(listingB, versionB)));

        using var check = NewContext();
        var stored = new EfListingRepository(check).Get(seeded.Id)!;
        Assert.Equal(ListingStatus.Reserved, stored.Status);
        Assert.Equal(versionA + 1, stored.Version);
    }

    [Fact]
    public void Reserving_persists_the_reservation_and_a_second_buyer_gets_conflict()
    {
        var (_, buyer1, buyer2, listing) = Seed();

        using (var db = NewContext())
        {
            var result = NewReserveHandler(db).Handle(new ReserveListingCommand(listing.Id, buyer1.Id, listing.Version));
            Assert.True(result.IsSuccess);
        }

        using (var db = NewContext())
        {
            var result = NewReserveHandler(db).Handle(new ReserveListingCommand(listing.Id, buyer2.Id, listing.Version));
            Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        }

        using var check = NewContext();
        var holder = new EfMemberRepository(check).FindHolderOfActiveReservation(listing.Id, _clock.GetUtcNow());
        Assert.NotNull(holder);
        Assert.Equal(buyer1.Id, holder!.Id);
        Assert.Equal(ReservationStatus.Active, holder.Reservations[0].Status);
    }

    [Fact]
    public void A_failed_commit_rolls_back_every_aggregate_in_the_change_set()
    {
        var (_, buyer1, buyer2, seeded) = Seed();

        using var dbA = NewContext();
        using var dbB = NewContext();
        var listingA = new EfListingRepository(dbA).Get(seeded.Id)!;
        var buyerA = new EfMemberRepository(dbA).GetById(buyer1.Id)!;
        var listingB = new EfListingRepository(dbB).Get(seeded.Id)!;
        var buyerB = new EfMemberRepository(dbB).GetById(buyer2.Id)!;
        var (lvA, mvA, lvB, mvB) = (listingA.Version, buyerA.Version, listingB.Version, buyerB.Version);

        buyerA.ReserveListing(listingA, _clock.GetUtcNow());
        buyerB.ReserveListing(listingB, _clock.GetUtcNow());

        Assert.True(new EfUnitOfWork(dbA).Commit(new ChangeSet().Update(listingA, lvA).Update(buyerA, mvA)));
        Assert.False(new EfUnitOfWork(dbB).Commit(new ChangeSet().Update(listingB, lvB).Update(buyerB, mvB)));

        using var check = NewContext();
        var loser = new EfMemberRepository(check).GetById(buyer2.Id)!;
        Assert.Equal(0, loser.Reservations.Count);
        Assert.Equal(mvB, loser.Version);
    }

    [Fact]
    public void The_unique_email_index_is_enforced()
    {
        using var db = NewContext();
        var members = new EfMemberRepository(db);

        Assert.True(members.Add(new Member("A", "A", "same@x.ro", _clock.GetUtcNow())));
        Assert.False(members.Add(new Member("B", "B", "same@x.ro", _clock.GetUtcNow())));
    }
}
