/*using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.GetListingById;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.GetListingById;

public sealed class GetListingByIdHandlerTests
{
    private readonly FakeListingRepository _repository = new();
    private readonly GetListingByIdHandler _handler;

    public GetListingByIdHandlerTests()
    {
        _handler = new GetListingByIdHandler(_repository);
    }

    [Fact]
    public void Given_ExistingListing_When_Querying_Then_ReturnsItsDetails()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _repository.Add(listing);

        // Act
        var result = _handler.Handle(new GetListingByIdQuery(listing.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new
        {
            listing.Id,
            listing.SellerId,
            Title = "Calculus textbook",
            Category = "Books",
            Status = ListingStatus.Active,
            Version = 2,
            FavoritedByCount = 0,
            AskingPrice = new { Amount = 50m, Currency = "RON" }
        });
    }

    [Fact]
    public void Given_ListingWithOneFavorite_When_Querying_Then_ReportsFavoritedByCountOfOne()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _repository.Add(listing);
        MemberBuilder.Create().AddFavorite(listing);

        // Act
        var result = _handler.Handle(new GetListingByIdQuery(listing.Id));

        // Assert
        result.Value!.FavoritedByCount.Should().Be(1);
    }

    [Fact]
    public void Given_UnknownId_When_Querying_Then_ReturnsNotFoundError()
    {
        // Arrange
        var query = new GetListingByIdQuery(Guid.NewGuid());

        // Act
        var result = _handler.Handle(query);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }

    [Fact]
    public void Given_ExistingListing_When_Querying_Then_StateIsNotChanged()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _repository.Add(listing);

        // Act
        _handler.Handle(new GetListingByIdQuery(listing.Id));

        // Assert
        _repository.GetById(listing.Id)!.Version.Should().Be(2);
        _repository.GetAll().Should().HaveCount(1);
    }
}
*/