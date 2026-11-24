using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.ConfirmSale;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.ConfirmSale;

public sealed class ConfirmSaleHandlerTests
{
    private readonly FakeListingRepository _listings = new();
    private readonly FakeReservationRepository _reservations = new();
    private readonly FakeClock _clock = new();
    private readonly ConfirmSaleHandler _handler;

    public ConfirmSaleHandlerTests()
    {
        _handler = new ConfirmSaleHandler(_listings, _reservations, _clock);
    }

    [Fact]
    public async Task Given_SellerConfirmsOwnReservedListing_When_Confirming_Then_ReturnsSoldListing()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var listing = ListingBuilder.Reserved(sellerId: sellerId);
        await _listings.AddAsync(listing);
        // Seed the matching active reservation so ConfirmSale closes it too.
        var active = new CampusMarket.Domain.Reservations.Reservation(TestIds.Buyer, listing.Id, _clock.Now);
        _reservations.Seed(active);

        // Act
        var result = await _handler.HandleAsync(
            new ConfirmSaleCommand(listing.Id, sellerId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(ListingStatus.Sold);
    }

    [Fact]
    public async Task Given_NonSellerConfirmsListing_When_Confirming_Then_ReturnsForbidden()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var attackerId = Guid.NewGuid();
        var listing = ListingBuilder.Reserved(sellerId: sellerId);
        await _listings.AddAsync(listing);

        // Act: someone who is not the seller tries to confirm the sale.
        var result = await _handler.HandleAsync(
            new ConfirmSaleCommand(listing.Id, attackerId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Forbidden);
    }

    [Fact]
    public async Task Given_UnknownListing_When_Confirming_Then_ReturnsNotFound()
    {
        // Act
        var result = await _handler.HandleAsync(
            new ConfirmSaleCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        // Assert
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }
}
