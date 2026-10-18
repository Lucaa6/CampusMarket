using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Tests.Domain;

public class DomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 18, 9, 0, 0, TimeSpan.Zero);

    private static Listing NewListing(Guid sellerId) =>
        new(sellerId, "Item", "Books", ListingCondition.Good, 3, new Money(50), Now);

    [Fact]
    public void Money_must_be_positive_and_uppercases_the_currency()
    {
        Assert.Equal("EUR", new Money(1, " eur ").Currency);
        Assert.Throws<ArgumentException>(() => new Money(0));
    }

    [Fact]
    public void Every_listing_change_bumps_the_version()
    {
        var listing = NewListing(Guid.NewGuid());
        var buyerId = Guid.NewGuid();

        Assert.Equal(1, listing.Version);
        listing.Publish();
        Assert.Equal(2, listing.Version);
        listing.MarkAsReserved(buyerId);
        Assert.Equal(3, listing.Version);
        listing.ReleaseReservation();
        Assert.Equal(4, listing.Version);
    }

    [Fact]
    public void A_listing_follows_draft_active_reserved_sold()
    {
        var listing = NewListing(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => listing.MarkAsReserved(Guid.NewGuid()));
        listing.Publish();
        listing.MarkAsReserved(Guid.NewGuid());
        listing.ConfirmSale();

        Assert.Equal(ListingStatus.Sold, listing.Status);
        Assert.Throws<InvalidOperationException>(() => listing.MarkAsReserved(Guid.NewGuid()));
    }

    [Fact]
    public void A_clone_is_independent_of_the_original()
    {
        var listing = NewListing(Guid.NewGuid());
        var clone = listing.Clone();

        clone.Publish();

        Assert.Equal(ListingStatus.Draft, listing.Status);
        Assert.Equal(1, listing.Version);
    }

    [Fact]
    public void A_member_clone_has_its_own_reservations()
    {
        var seller = new Member("S", "S", "s@x.ro", Now);
        var buyer = new Member("B", "B", "b@x.ro", Now);
        var listing = NewListing(seller.Id);
        listing.Publish();

        var clone = buyer.Clone();
        clone.ReserveListing(listing, Now);

        Assert.Equal(0, buyer.Reservations.Count);
        Assert.Equal(1, clone.Reservations.Count);
        Assert.Equal(buyer.Version + 1, clone.Version);
    }

    [Fact]
    public void A_reservation_is_active_for_exactly_48_hours()
    {
        var reservation = new Reservation(Guid.NewGuid(), Guid.NewGuid(), Now);

        Assert.True(reservation.IsActive(Now + TimeSpan.FromHours(48) - TimeSpan.FromTicks(1)));
        Assert.False(reservation.IsActive(Now + TimeSpan.FromHours(48)));
    }
}
