using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Reservations.CancelReservation;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Reservations.CancelReservation;

public sealed class CancelReservationHandlerTests
{
    private readonly FakeReservationRepository _reservations = new();
    private readonly FakeListingRepository _listings = new();
    private readonly FakeClock _clock = new();
    private readonly CancelReservationHandler _handler;

    public CancelReservationHandlerTests()
    {
        _handler = new CancelReservationHandler(_reservations, _listings, _clock);
    }

    [Fact]
    public async Task Given_BuyerCancelsOwnReservation_When_Cancelling_Then_ReturnsSuccess()
    {
        // Arrange
        var buyerId = Guid.NewGuid();
        var listing = ListingBuilder.Active();
        listing.MarkAsReserved(buyerId);
        await _listings.AddAsync(listing);
        var reservation = new Reservation(buyerId, listing.Id, _clock.Now);
        _reservations.Seed(reservation);

        // Act
        var result = await _handler.HandleAsync(
            new CancelReservationCommand(reservation.Id, buyerId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(ReservationStatus.Cancelled);
    }

    [Fact]
    public async Task Given_OtherUserCancelsReservation_When_Cancelling_Then_ReturnsForbidden()
    {
        // Arrange
        var buyerId = Guid.NewGuid();
        var attackerId = Guid.NewGuid();
        var listing = ListingBuilder.Active();
        listing.MarkAsReserved(buyerId);
        await _listings.AddAsync(listing);
        var reservation = new Reservation(buyerId, listing.Id, _clock.Now);
        _reservations.Seed(reservation);

        // Act: a different member tries to cancel someone else's reservation.
        var result = await _handler.HandleAsync(
            new CancelReservationCommand(reservation.Id, attackerId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Forbidden);

        // The reservation must remain untouched.
        (await _reservations.GetByIdAsync(reservation.Id))!.Status.Should().Be(ReservationStatus.Active);
    }

    [Fact]
    public async Task Given_UnknownReservation_When_Cancelling_Then_ReturnsNotFound()
    {
        // Act
        var result = await _handler.HandleAsync(
            new CancelReservationCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        // Assert
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }
}
