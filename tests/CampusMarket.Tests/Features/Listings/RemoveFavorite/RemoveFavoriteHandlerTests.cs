using CampusMarket.Features.Listings.RemoveFavorite;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.RemoveFavorite;

public sealed class RemoveFavoriteHandlerTests
{
    private readonly FakeListingRepository _listings = new();
    private readonly FakeMemberRepository _members = new();
    private readonly RemoveFavoriteHandler _handler;

    public RemoveFavoriteHandlerTests()
    {
        _handler = new RemoveFavoriteHandler(_listings, _members);
    }

    [Fact]
    public async Task Given_UnknownListing_When_Removing_Then_ReturnsNotFound()
    {
        // Arrange
        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new RemoveFavoriteCommand(TestIds.Unknown, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Given_ListingNotInFavorites_When_Removing_Then_ReturnsNotFound()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new RemoveFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Given_Favorited_When_Removing_Then_SucceedsAndClearsFavorite()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        var member = MemberBuilder.Create();
        member.AddFavorite(listing);
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new RemoveFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var favorites = await _listings.GetFavoritesByMemberAsync(member.Id);
        favorites.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_ConcurrentChange_When_Saving_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        var member = MemberBuilder.Create();
        member.AddFavorite(listing);
        await _members.AddAsync(member);

        _members.ThrowConflictOnUpdate = true;

        // Act
        var result = await _handler.HandleAsync(
            new RemoveFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }
}
