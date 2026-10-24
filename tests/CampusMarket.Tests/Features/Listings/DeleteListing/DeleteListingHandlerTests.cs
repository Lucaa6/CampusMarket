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
    public void Given_ExistingListing_When_Deleting_Then_ReturnsSuccess()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);

        // Act
        var result = _handler.Handle(new DeleteListingCommand(listing.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Given_ExistingListing_When_Deleting_Then_ListingIsRemoved()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);

        // Act
        _handler.Handle(new DeleteListingCommand(listing.Id));

        // Assert
        _repository.GetById(listing.Id).Should().BeNull();
    }

    [Fact]
    public void Given_UnknownId_When_Deleting_Then_ReturnsNotFoundError()
    {
        // Arrange
        var command = new DeleteListingCommand(Guid.NewGuid());

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }
}
