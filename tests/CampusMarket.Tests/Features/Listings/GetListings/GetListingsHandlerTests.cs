/*using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.GetListings;

public sealed class GetListingsHandlerTests
{
    private static readonly DateTimeOffset Older = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Newer = new(2026, 1, 2, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeListingRepository _repository = new();
    private readonly GetListingsHandler _handler;

    public GetListingsHandlerTests()
    {
        _handler = new GetListingsHandler(_repository);
    }

    private static Guid[] IdsOf(Result<GetListingsResponse> result) =>
        result.Value!.Items.Select(i => i.Id).ToArray();

    [Fact]
    public void Given_NoListings_When_Querying_Then_ReturnsEmptyResponse()
    {
        // Arrange
        var query = new GetListingsQuery(null, null, null, 1, 10);

        // Act
        var result = _handler.Handle(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(0);
        result.Value.Items.Should().BeEmpty();
    }

    [Fact]
    public void Given_TwoListings_When_QueryingWithoutFilters_Then_ReturnsNewestFirst()
    {
        // Arrange
        var older = ListingBuilder.Draft(createdAt: Older);
        var newer = ListingBuilder.Draft(createdAt: Newer);
        _repository.Add(older);
        _repository.Add(newer);

        // Act
        var result = _handler.Handle(new GetListingsQuery(null, null, null, 1, 10));

        // Assert
        result.Value!.Count.Should().Be(2);
        IdsOf(result).Should().Equal(newer.Id, older.Id);
    }

    [Fact]
    public void Given_MixedCategories_When_FilteringByCategoryIgnoringCaseAndSpaces_Then_ReturnsOnlyMatches()
    {
        // Arrange
        var book = ListingBuilder.Draft(category: "Books");
        var laptop = ListingBuilder.Draft(category: "Laptops");
        _repository.Add(book);
        _repository.Add(laptop);

        // Act
        var result = _handler.Handle(new GetListingsQuery("  bOOks ", null, null, 1, 10));

        // Assert
        IdsOf(result).Should().Equal(book.Id);
    }

    [Fact]
    public void Given_BlankCategory_When_Querying_Then_FilterIsIgnored()
    {
        // Arrange
        _repository.Add(ListingBuilder.Draft(category: "Books"));
        _repository.Add(ListingBuilder.Draft(category: "Laptops"));

        // Act
        var result = _handler.Handle(new GetListingsQuery("   ", null, null, 1, 10));

        // Assert
        result.Value!.Count.Should().Be(2);
    }

    [Fact]
    public void Given_DifferentStatuses_When_FilteringByStatus_Then_ReturnsOnlyThatStatus()
    {
        // Arrange
        var draft = ListingBuilder.Draft();
        var active = ListingBuilder.Active();
        _repository.Add(draft);
        _repository.Add(active);

        // Act
        var result = _handler.Handle(new GetListingsQuery(null, ListingStatus.Active, null, 1, 10));

        // Assert
        IdsOf(result).Should().Equal(active.Id);
    }

    [Fact]
    public void Given_CategoryAndStatusFilters_When_Querying_Then_ReturnsListingsMatchingBoth()
    {
        // Arrange
        var activeBook = ListingBuilder.Active(category: "Books");
        var draftBook = ListingBuilder.Draft(category: "Books");
        var activeLaptop = ListingBuilder.Active(category: "Laptops");
        _repository.Add(activeBook);
        _repository.Add(draftBook);
        _repository.Add(activeLaptop);

        // Act
        var result = _handler.Handle(new GetListingsQuery("Books", ListingStatus.Active, null, 1, 10));

        // Assert
        IdsOf(result).Should().Equal(activeBook.Id);
    }

    [Fact]
    public void Given_NoListingMatchesFilter_When_Querying_Then_ReturnsEmptyResponse()
    {
        // Arrange
        _repository.Add(ListingBuilder.Draft(category: "Books"));

        // Act
        var result = _handler.Handle(new GetListingsQuery("Laptops", null, null, 1, 10));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(0);
    }

    [Fact]
    public void Given_ExistingListings_When_Querying_Then_StateIsNotChanged()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _repository.Add(listing);

        // Act
        _handler.Handle(new GetListingsQuery(null, null, null, 1, 10));

        // Assert
        _repository.GetAll().Should().ContainSingle().Which.Version.Should().Be(2);
    }
}*/