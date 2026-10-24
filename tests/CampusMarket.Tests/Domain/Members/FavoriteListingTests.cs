using CampusMarket.Domain.Members;

namespace CampusMarket.Tests.Domain.Members;

public sealed class FavoriteListingTests
{
    [Fact]
    public void Given_ValidIds_When_Creating_Then_KeepsIds()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        var listingId = Guid.NewGuid();

        // Act
        var favorite = new FavoriteListing(memberId, listingId);

        // Assert
        favorite.MemberId.Should().Be(memberId);
        favorite.ListingId.Should().Be(listingId);
    }

    [Fact]
    public void Given_NoAddedAt_When_Creating_Then_AddedAtIsSet()
    {
        // Arrange
        var memberId = Guid.NewGuid();

        // Act
        var favorite = new FavoriteListing(memberId, Guid.NewGuid());

        // Assert
        favorite.AddedAt.Should().NotBe(default(DateTimeOffset));
    }

    [Fact]
    public void Given_ExplicitAddedAt_When_Creating_Then_UsesIt()
    {
        // Arrange
        var addedAt = new DateTimeOffset(2026, 2, 2, 8, 30, 0, TimeSpan.Zero);

        // Act
        var favorite = new FavoriteListing(Guid.NewGuid(), Guid.NewGuid(), addedAt);

        // Assert
        favorite.AddedAt.Should().Be(addedAt);
    }

    [Fact]
    public void Given_EmptyMemberId_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var listingId = Guid.NewGuid();

        // Act
        var act = () => new FavoriteListing(Guid.Empty, listingId);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("MemberId cannot be empty.");
    }

    [Fact]
    public void Given_EmptyListingId_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var memberId = Guid.NewGuid();

        // Act
        var act = () => new FavoriteListing(memberId, Guid.Empty);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("ListingId cannot be empty.");
    }
}
