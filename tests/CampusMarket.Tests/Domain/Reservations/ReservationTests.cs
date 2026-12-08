/*using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Domain.Reservations;

public sealed class ReservationTests
{
    private readonly FakeClock _clock = new();

    private (Listing Listing, Reservation Reservation) ReserveActiveListing()
    {
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create().ReserveListing(listing, _clock.Now);
        return (listing, reservation);
    }

    // ---------- Constructor ----------

    [Fact]
    public void Given_ValidIds_When_Creating_Then_IsActiveAndExpiresIn48Hours()
    {
        // Arrange
        var buyerId = Guid.NewGuid();
        var listingId = Guid.NewGuid();

        // Act
        var reservation = new Reservation(buyerId, listingId, _clock.Now);

        // Assert
        reservation.BuyerId.Should().Be(buyerId);
        reservation.ListingId.Should().Be(listingId);
        reservation.Id.Should().NotBeEmpty();
        reservation.Status.Should().Be(ReservationStatus.Active);
        reservation.CreatedAt.Should().Be(_clock.Now);
        reservation.ExpiresAt.Should().Be(_clock.Now.AddHours(48));
    }

    [Fact]
    public void Given_EmptyBuyerId_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var listingId = Guid.NewGuid();

        // Act
        var act = () => new Reservation(Guid.Empty, listingId, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("BuyerId cannot be empty.");
    }

    [Fact]
    public void Given_EmptyListingId_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var buyerId = Guid.NewGuid();

        // Act
        var act = () => new Reservation(buyerId, Guid.Empty, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("ListingId cannot be empty.");
    }

    // ---------- IsActive ----------

    [Theory]
    [InlineData(0, true)]
    [InlineData(47, true)]
    [InlineData(48, false)]
    [InlineData(49, false)]
    public void Given_ActiveReservation_When_CheckingAfterHours_Then_IsActiveOnlyBeforeExpiry(int hours, bool expected)
    {
        // Arrange
        var reservation = new Reservation(Guid.NewGuid(), Guid.NewGuid(), _clock.Now);
        var checkTime = _clock.Now.AddHours(hours);

        // Act
        var isActive = reservation.IsActive(checkTime);

        // Assert
        isActive.Should().Be(expected);
    }

    [Fact]
    public void Given_CancelledReservation_When_CheckingBeforeExpiry_Then_IsNotActive()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        reservation.Cancel(listing, _clock.Now);

        // Act
        var isActive = reservation.IsActive(_clock.Now);

        // Assert
        isActive.Should().BeFalse();
    }

    // ---------- Cancel ----------

    [Fact]
    public void Given_ActiveReservation_When_Cancelling_Then_ReservationCancelledAndListingActiveAgain()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();

        // Act
        reservation.Cancel(listing, _clock.Now);

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Cancelled);
        listing.Status.Should().Be(ListingStatus.Active);
    }

    [Fact]
    public void Given_NullListing_When_Cancelling_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var (_, reservation) = ReserveActiveListing();

        // Act
        var act = () => reservation.Cancel(null!, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Given_OtherListing_When_Cancelling_Then_ThrowsArgumentException()
    {
        // Arrange
        var (_, reservation) = ReserveActiveListing();
        var otherListing = ListingBuilder.Active();

        // Act
        var act = () => reservation.Cancel(otherListing, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Listing does not match reservation.");
    }

    [Fact]
    public void Given_ExpiredReservation_When_Cancelling_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(48));

        // Act
        var act = () => reservation.Cancel(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot cancel an expired or non-active reservation.");
    }

    [Fact]
    public void Given_AlreadyCancelledReservation_When_Cancelling_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        reservation.Cancel(listing, _clock.Now);

        // Act
        var act = () => reservation.Cancel(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    // ---------- ConfirmSale ----------

    [Fact]
    public void Given_ActiveReservation_When_ConfirmingSale_Then_ReservationCompletedAndListingSold()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();

        // Act
        reservation.ConfirmSale(listing, _clock.Now);

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Completed);
        listing.Status.Should().Be(ListingStatus.Sold);
    }

    [Fact]
    public void Given_NullListing_When_ConfirmingSale_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var (_, reservation) = ReserveActiveListing();

        // Act
        var act = () => reservation.ConfirmSale(null!, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Given_OtherListing_When_ConfirmingSale_Then_ThrowsArgumentException()
    {
        // Arrange
        var (_, reservation) = ReserveActiveListing();
        var otherListing = ListingBuilder.Active();

        // Act
        var act = () => reservation.ConfirmSale(otherListing, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Listing does not match reservation.");
    }

    [Fact]
    public void Given_ExpiredReservation_When_ConfirmingSale_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var act = () => reservation.ConfirmSale(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot confirm sale for an expired or non-active reservation.");
    }

    [Fact]
    public void Given_CancelledReservation_When_ConfirmingSale_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var (listing, reservation) = ReserveActiveListing();
        reservation.Cancel(listing, _clock.Now);

        // Act
        var act = () => reservation.ConfirmSale(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
}
*/