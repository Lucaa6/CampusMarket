using CampusMarket.Features.Listings.AddFavorite;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.AddFavorite;

public sealed class AddFavoriteHandlerTests
{
    private readonly FakeListingRepository _listings = new();
    private readonly FakeMemberRepository _members = new();
    private readonly AddFavoriteHandler _handler;

    public AddFavoriteHandlerTests()
    {
        _handler = new AddFavoriteHandler(_listings, _members);
    }

    [Fact]
    public async Task Given_UnknownListing_When_Adding_Then_ReturnsNotFound()
    {
        // Arrange
        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new AddFavoriteCommand(TestIds.Unknown, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Given_UnknownMember_When_Adding_Then_ReturnsNotFound()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        // Act
        var result = await _handler.HandleAsync(
            new AddFavoriteCommand(listing.Id, TestIds.Unknown), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Given_ValidListingAndMember_When_Adding_Then_SucceedsAndPersistsFavorite()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new AddFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.ListingId.Should().Be(listing.Id);
        result.Value.MemberId.Should().Be(member.Id);

        var favorites = await _listings.GetFavoritesByMemberAsync(member.Id);
        favorites.Should().ContainSingle().Which.Id.Should().Be(listing.Id);
    }

    [Fact]
    public async Task Given_AlreadyFavorited_When_AddingAgain_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        await _handler.HandleAsync(new AddFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Act: add the same listing a second time.
        var result = await _handler.HandleAsync(
            new AddFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public async Task Given_ConcurrentChange_When_Saving_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        _members.ThrowConflictOnUpdate = true;

        // Act
        var result = await _handler.HandleAsync(
            new AddFavoriteCommand(listing.Id, member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }
}
