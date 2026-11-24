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
    private async Task<(Listing Listing, Reservation Reservation)> ArrangeReservedListing(string email = "buyer@campus.ro")
    {
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create(email).ReserveListing(listing, _clock.Now);
        await _listings.AddAsync(listing);
        await _reservations.AddAsync(reservation);
        return (listing, reservation);
    }

    [Fact]
    public async Task Given_NoReservations_When_Handling_Then_ReturnsZero()
    {
        // Arrange (empty repositories)

        // Act
        var result = await _handler.HandleAsync(new ExpireReservationsCommand(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.ExpiredCount.Should().Be(0);
    }

    [Fact]
    public async Task Given_ReservationWithinWindow_When_Handling_Then_ReturnsZeroAndKeepsReserved()
    {
        // Arrange
        var (listing, reservation) = await ArrangeReservedListing();
        _clock.Advance(TimeSpan.FromHours(10));

        // Act
        var result = await _handler.HandleAsync(new ExpireReservationsCommand(), CancellationToken.None);

        // Assert
        result.Value!.ExpiredCount.Should().Be(0);
        (await _reservations.GetByIdAsync(reservation.Id))!.Status.Should().Be(ReservationStatus.Active);
        (await _listings.GetByIdAsync(listing.Id))!.Status.Should().Be(ListingStatus.Reserved);
    }

    [Fact]
    public async Task Given_OverdueReservation_When_Handling_Then_ExpiresItAndReleasesListing()
    {
        // Arrange
        var (listing, reservation) = await ArrangeReservedListing();
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var result = await _handler.HandleAsync(new ExpireReservationsCommand(), CancellationToken.None);

        // Assert
        result.Value!.ExpiredCount.Should().Be(1);
        (await _reservations.GetByIdAsync(reservation.Id))!.Status.Should().Be(ReservationStatus.Expired);
        (await _listings.GetByIdAsync(listing.Id))!.Status.Should().Be(ListingStatus.Active);
    }

    [Fact]
    public async Task Given_SeveralOverdueReservations_When_Handling_Then_CountsAllExpired()
    {
        // Arrange
        await ArrangeReservedListing("one@campus.ro");
        await ArrangeReservedListing("two@campus.ro");
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var result = await _handler.HandleAsync(new ExpireReservationsCommand(), CancellationToken.None);

        // Assert
        result.Value!.ExpiredCount.Should().Be(2);
    }

    [Fact]
    public async Task Given_OverdueReservationWhoseListingIsMissing_When_Handling_Then_SkipsItAndReturnsZero()
    {
        // Arrange: an Active overdue reservation whose listing is not in the repository.
        var listing = ListingBuilder.Active();
        var reservation = MemberBuilder.Create().ReserveListing(listing, _clock.Now);
        await _reservations.AddAsync(reservation); // listing deliberately NOT added
        _clock.Advance(TimeSpan.FromHours(49));

        // Act
        var result = await _handler.HandleAsync(new ExpireReservationsCommand(), CancellationToken.None);

        // Assert
        result.Value!.ExpiredCount.Should().Be(0);
    }

    [Fact]
    public async Task Given_ConcurrentWriteWinsDuringSweep_When_Handling_Then_SkipsListingAndReturnsZero()
    {
        // Arrange: the listing update loses a race with another request.
        await ArrangeReservedListing();
        _clock.Advance(TimeSpan.FromHours(49));
        _listings.ThrowConflictOnUpdate = true;

        // Act
        var result = await _handler.HandleAsync(new ExpireReservationsCommand(), CancellationToken.None);

        // Assert: the sweep swallows the conflict and does not count that listing.
        result.IsSuccess.Should().BeTrue();
        result.Value!.ExpiredCount.Should().Be(0);
    }
}
