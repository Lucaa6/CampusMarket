using CampusMarket.Features.Members.GetMyFavorites;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.GetMyFavorites;

public sealed class GetMyFavoritesHandlerTests
{
    private readonly FakeListingRepository _listings = new();
    private readonly FakeMemberRepository _members = new();
    private readonly GetMyFavoritesHandler _handler;

    public GetMyFavoritesHandlerTests()
    {
        _handler = new GetMyFavoritesHandler(_members, _listings);
    }

    [Fact]
    public async Task Given_UnknownMember_When_Querying_Then_ReturnsNotFound()
    {
        // Act
        var result = await _handler.HandleAsync(
            new GetMyFavoritesQuery(TestIds.Unknown), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Given_MemberWithNoFavorites_When_Querying_Then_ReturnsEmptyList()
    {
        // Arrange
        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new GetMyFavoritesQuery(member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(0);
        result.Value.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_MemberWithFavorites_When_Querying_Then_ReturnsOnlyOwnFavorites()
    {
        // Arrange
        var favorited = ListingBuilder.Active();
        var notFavorited = ListingBuilder.Active();
        await _listings.AddAsync(favorited);
        await _listings.AddAsync(notFavorited);

        var member = MemberBuilder.Create();
        member.AddFavorite(favorited);
        await _members.AddAsync(member);

        // A different member's favorite must not leak in.
        var other = MemberBuilder.Create(email: "other@campus.ro");
        other.AddFavorite(notFavorited);
        await _members.AddAsync(other);

        // Act
        var result = await _handler.HandleAsync(
            new GetMyFavoritesQuery(member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(1);
        result.Value.Items.Single().Id.Should().Be(favorited.Id);
    }
}
