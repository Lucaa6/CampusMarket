using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.UpdateListing;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.UpdateListing;

public sealed class UpdateListingHandlerTests
{
    private readonly FakeListingRepository _repository = new();
    private readonly UpdateListingHandler _handler;

    public UpdateListingHandlerTests()
    {
        _handler = new UpdateListingHandler(_repository);
    }

    private static UpdateListingCommand ValidCommand(Guid id) =>
        new(id, "Physics", "Science", ListingCondition.Worn, 24, 30m, "EUR");

    [Fact]
    public void Given_ExistingListing_When_Updating_Then_ReturnsUpdatedListing()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);

        // Act
        var result = _handler.Handle(ValidCommand(listing.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new
        {
            listing.Id,
            Title = "Physics",
            Category = "Science",
            Condition = ListingCondition.Worn,
            AgeInMonths = 24,
            Version = 2,
            AskingPrice = new { Amount = 30m, Currency = "EUR" }
        });
    }

    [Fact]
    public void Given_ExistingListing_When_Updating_Then_StoredListingHasNewDetails()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);

        // Act
        _handler.Handle(ValidCommand(listing.Id));

        // Assert
        _repository.GetById(listing.Id)!.Title.Should().Be("Physics");
    }

    [Fact]
    public void Given_UnknownId_When_Updating_Then_ReturnsNotFoundError()
    {
        // Arrange
        var command = ValidCommand(Guid.NewGuid());

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }

    [Fact]
    public void Given_BlankTitle_When_Updating_Then_ReturnsValidationError()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);
        var command = ValidCommand(listing.Id) with { Title = " " };

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Validation("Title cannot be empty."));
    }

    [Fact]
    public void Given_ZeroPrice_When_Updating_Then_ReturnsValidationError()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);
        var command = ValidCommand(listing.Id) with { Price = 0m };

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Validation("Price amount must be greater than zero."));
    }

    [Fact]
    public void Given_SoldListing_When_Updating_Then_ReturnsConflictError()
    {
        // Arrange
        var listing = ListingBuilder.Sold();
        _repository.Add(listing);

        // Act
        var result = _handler.Handle(ValidCommand(listing.Id));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("Cannot update a sold listing."));
    }

    [Fact]
    public void Given_ListingDeletedConcurrently_When_Updating_Then_ReturnsNotFoundError()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _repository.Add(listing);
        _repository.RejectUpdates = true;

        // Act
        var result = _handler.Handle(ValidCommand(listing.Id));

        // Assert
        result.Error.Should().Be(Error.NotFound("Listing was deleted concurrently."));
    }
}
