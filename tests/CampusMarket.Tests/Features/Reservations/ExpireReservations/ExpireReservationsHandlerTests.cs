using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Reservations.ExpireReservations;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Reservations.ExpireReservations;

public sealed class ExpireReservationsHandlerTests
{
    private readonly FakeListingRepository _listings = new();
    private readonly FakeReservationRepository _reservations = new();
    private readonly FakeClock _clock = new();
    private readonly ExpireReservationsHandler _handler;

    public ExpireReservationsHandlerTests()
    {
        _handler = new ExpireReservationsHandler(_reservations, _listings, _clock);
    }

    // Reserves a listing through the domain, stores both, and returns them.
    private (Listing Listing, Reservation Reservation) ArrangeReservedListing(string email = "buyer@campus.ro")
    {
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create(email).ReserveListing(listing, _clock.Now);
        _listings.Add(listing);
        _reservations.Add(reservation);
        return (listing, reservation);
    }

    [Fact]
    public void Given_NoReservations_When_Handling_Then_ReturnsZero()
    {
        // Arrange (empty repositories)

        // Act
        var result = _handler.Handle(new ExpireReservationsCommand());

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.ExpiredCount.Should().Be(0);
    }

    [Fact]
    public void Given_ReservationWithinWindow_When_Handling_Then_ReturnsZeroAndKeepsReserved()
    {
        // Arrange
        var (listing, reservation) = ArrangeReservedListing();
        _clock.Advance(TimeSpan.FromHours(10));

        // Act
        var result = _handler.Handle(new ExpireReservationsCommand());

        // Assert
        result.Value!.ExpiredCount.Should().Be(0);
        _reservations.GetById(reservation.Id)!.Status.Should().Be(ReservationStatus.Active);
        _listings.GetById(listing.Id)!.Status.Should().Be(ListingStatus.Reserved);
    }

    [Fact]
    public void Given_OverdueReservation_When_Handling_Then_ExpiresItAndReleasesListing()
    {
        // Arrange
        var (listing, reservation) = ArrangeReservedListing();
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var result = _handler.Handle(new ExpireReservationsCommand());

        // Assert
        result.Value!.ExpiredCount.Should().Be(1);
        _reservations.GetById(reservation.Id)!.Status.Should().Be(ReservationStatus.Expired);
        _listings.GetById(listing.Id)!.Status.Should().Be(ListingStatus.Active);
    }

    [Fact]
    public void Given_SeveralOverdueReservations_When_Handling_Then_CountsAllExpired()
    {
        // Arrange
        ArrangeReservedListing("one@campus.ro");
        ArrangeReservedListing("two@campus.ro");
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var result = _handler.Handle(new ExpireReservationsCommand());

        // Assert
        result.Value!.ExpiredCount.Should().Be(2);
    }

    [Fact]
    public void Given_OverdueReservationWhoseListingIsMissing_When_Handling_Then_SkipsItAndReturnsZero()
    {
        // Arrange: an Active overdue reservation whose listing is not in the repository.
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create().ReserveListing(listing, _clock.Now);
        _reservations.Add(reservation); // listing deliberately NOT added
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var result = _handler.Handle(new ExpireReservationsCommand());

        // Assert
        result.Value!.ExpiredCount.Should().Be(0);
    }

    [Fact]
    public void Given_ConcurrentWriteWinsDuringSweep_When_Handling_Then_SkipsListingAndReturnsZero()
    {
        // Arrange: the listing update loses a race with another request.
        ArrangeReservedListing();
        _clock.Advance(TimeSpan.FromHours(49));
        _listings.ThrowConflictOnUpdate = true;

        // Act
        var result = _handler.Handle(new ExpireReservationsCommand());

        // Assert: the sweep swallows the conflict and does not count that listing.
        result.IsSuccess.Should().BeTrue();
        result.Value!.ExpiredCount.Should().Be(0);
    }
}
