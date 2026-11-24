using CampusMarket.Features.Listings.DeleteListing;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.DeleteListing;

public sealed class DeleteListingHandlerTests
{
    private readonly FakeListingRepository _repository = new();
    private readonly DeleteListingHandler _handler;

    public DeleteListingHandlerTests()
    {
        _handler = new DeleteListingHandler(_repository);
    }

    [Fact]
    public async Task Given_ExistingListing_When_Deleting_Then_ReturnsSuccess()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        await _repository.AddAsync(listing);

        // Act
        var result = await _handler.HandleAsync(new DeleteListingCommand(listing.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public async Task Given_AlreadyDeletedListing_When_Deleting_Then_ReturnsNotFoundError()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        await _repository.AddAsync(listing);
        var command = new DeleteListingCommand(listing.Id);
        await _handler.HandleAsync(command, CancellationToken.None);

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }

    [Fact]
    public async Task Given_UnknownId_When_Deleting_Then_ReturnsNotFoundError()
    {
        // Arrange
        var command = new DeleteListingCommand(TestIds.Unknown);

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }
}
