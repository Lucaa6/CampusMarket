using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Domain.Reservations;

public sealed class ReservationExpiryTests
{
    private readonly FakeClock _clock = new();

    private (Listing Listing, Reservation Reservation) ReserveActiveListing()
    {
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create().ReserveListing(listing, _clock.Now);
        return (listing, reservation);
    }

    // ---------- Reservation.Expire ----------

    [Fact]
    public void Given_OverdueReservation_When_Expiring_Then_ReservationExpiredAndListingActiveAgain()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(48));

        // Act
        reservation.Expire(listing, _clock.Now);

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Expired);
        listing.Status.Should().Be(ListingStatus.Active);
    }

    [Fact]
    public void Given_NullListing_When_Expiring_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var (_, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(48));

        // Act
        var act = () => reservation.Expire(null!, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Given_OtherListing_When_Expiring_Then_ThrowsArgumentException()
    {
        // Arrange
        var (_, reservation) = ReserveActiveListing();
        var otherListing = ListingBuilder.Active();
        _clock.Advance(TimeSpan.FromHours(48));

        // Act
        var act = () => reservation.Expire(otherListing, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Listing does not match reservation.");
    }

    [Fact]
    public void Given_NonActiveReservation_When_Expiring_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        reservation.Cancel(listing, _clock.Now);
        _clock.Advance(TimeSpan.FromHours(48));

        // Act
        var act = () => reservation.Expire(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Only active reservations can expire.");
    }

    [Fact]
    public void Given_ReservationStillWithinWindow_When_Expiring_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(47));

        // Act
        var act = () => reservation.Expire(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Reservation has not expired yet.");
    }

    [Fact]
    public void Given_ListingAlreadySoldAfterWindow_When_Expiring_Then_ReservationExpiredButListingStaysSold()
    {
        // Arrange: the seller confirmed the sale after the 48h window, so there is nothing to release.
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create().ReserveListing(listing, _clock.Now);
        _clock.Advance(TimeSpan.FromHours(48));
        listing.ConfirmSale();

        // Act
        reservation.Expire(listing, _clock.Now);

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Expired);
        listing.Status.Should().Be(ListingStatus.Sold);
    }

    // ---------- ReservationExpiry.ExpireOverdue ----------

    [Fact]
    public void Given_OverdueReservation_When_ExpiringOverdue_Then_ReturnsOneAndReleasesListing()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var released = ReservationExpiry.ExpireOverdue(listing, new[] { reservation }, _clock.Now);

        // Assert
        released.Should().Be(1);
        reservation.Status.Should().Be(ReservationStatus.Expired);
        listing.Status.Should().Be(ListingStatus.Active);
    }

    [Fact]
    public void Given_ReservationWithinWindow_When_ExpiringOverdue_Then_ReturnsZeroAndKeepsReserved()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(10));

        // Act
        var released = ReservationExpiry.ExpireOverdue(listing, new[] { reservation }, _clock.Now);

        // Assert
        released.Should().Be(0);
        reservation.Status.Should().Be(ReservationStatus.Active);
        listing.Status.Should().Be(ListingStatus.Reserved);
    }

    [Fact]
    public void Given_ReservationOfAnotherListing_When_ExpiringOverdue_Then_IsIgnored()
    {
        // Arrange
        var (listing, _) = ReserveActiveListing();
        var otherListing = ListingBuilder.Active();
        var otherReservation = MemberBuilder.Create("other@campus.ro").ReserveListing(otherListing, _clock.Now);
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var released = ReservationExpiry.ExpireOverdue(listing, new[] { otherReservation }, _clock.Now);

        // Assert
        released.Should().Be(0);
        otherReservation.Status.Should().Be(ReservationStatus.Active);
    }

    [Fact]
    public void Given_NullListing_When_ExpiringOverdue_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var reservations = Array.Empty<Reservation>();

        // Act
        var act = () => ReservationExpiry.ExpireOverdue(null!, reservations, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Given_NullReservations_When_ExpiringOverdue_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var listing = ListingBuilder.Active();

        // Act
        var act = () => ReservationExpiry.ExpireOverdue(listing, null!, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}
