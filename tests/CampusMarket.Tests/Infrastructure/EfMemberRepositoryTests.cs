using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Infrastructure.Sqlite;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Tests.Infrastructure;

public sealed class EfMemberRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;

    public EfMemberRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var db = NewContext();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task Given_DuplicateEmail_When_AddingDirectlyToSqlite_Then_ThrowsDuplicateEmailException()
    {
        var first = new Member("Ana", "Pop", "ana@campus.ro");
        var second = new Member("Maria", "Ionescu", "ana@campus.ro");

        await using (var db = NewContext())
        {
            var repo = new EfMemberRepository(db);
            await repo.AddAsync(first);
        }

        await using (var db = NewContext())
        {
            var repo = new EfMemberRepository(db);
            var act = async () => await repo.AddAsync(second);

            await act.Should().ThrowAsync<DuplicateEmailException>();
        }
    }

    [Fact]
    public async Task Given_MemberWithReservationAndFavorite_When_LoadedById_Then_LoadsBothCollectionsConsistently()
    {
        var now = DateTimeOffset.UtcNow;
        var seller = new Member("Vanzator", "Test", "seller@campus.ro");
        var buyer = new Member("Cumparator", "Test", "buyer@campus.ro");
        var listing1 = new Listing(seller.Id, "Laptop", "Electronics", ListingCondition.Good, 12, new Money(1200m));
        var listing2 = new Listing(seller.Id, "Carte", "Books", ListingCondition.New, 1, new Money(50m));
        listing1.Publish();
        listing2.Publish();

        var reservation = buyer.ReserveListing(listing1, now);
        buyer.AddFavorite(listing2, now);

        await using (var db = NewContext())
        {
            db.AddRange(seller, buyer, listing1, listing2, reservation);
            await db.SaveChangesAsync();
        }

        await using (var db = NewContext())
        {
            var repo = new EfMemberRepository(db);
            var loaded = await repo.GetByIdAsync(buyer.Id);

            loaded.Should().NotBeNull();
            loaded!.Reservations.Should().ContainSingle(r => r.Id == reservation.Id);
            loaded.FavoriteListings.Should().ContainSingle(f => f.ListingId == listing2.Id);
        }
    }

    [Fact]
    public async Task Given_ActiveOuterTransaction_When_LoadedById_Then_ReusesExistingTransaction()
    {
        var member = new Member("Ana", "Pop", "tx@campus.ro");

        await using (var db = NewContext())
        {
            db.Members.Add(member);
            await db.SaveChangesAsync();
        }

        await using (var db = NewContext())
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            var repo = new EfMemberRepository(db);
            var loaded = await repo.GetByIdAsync(member.Id);

            loaded.Should().NotBeNull();
            db.Database.CurrentTransaction.Should().BeSameAs(tx);
            await tx.CommitAsync();
        }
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
