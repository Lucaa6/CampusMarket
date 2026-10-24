using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Tests.Builders;

namespace CampusMarket.Tests.Domain.Listings;

public sealed class ListingTests
{
    private static readonly Money Price = new(50m);

    // ---------- Constructor ----------

    [Fact]
    public void Given_ValidDetails_When_Creating_Then_StartsAsDraftWithVersionOne()
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var listing = new Listing(sellerId, "Calculus", "Books", ListingCondition.Good, 12, Price);

        // Assert
        listing.SellerId.Should().Be(sellerId);
        listing.Id.Should().NotBeEmpty();
        listing.Status.Should().Be(ListingStatus.Draft);
        listing.Version.Should().Be(1);
        listing.AskingPrice.Should().Be(Price);
        listing.FavoritedBy.Should().BeEmpty();
    }

    [Fact]
    public void Given_PaddedTitleAndCategory_When_Creating_Then_TrimsBoth()
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var listing = new Listing(sellerId, "  Calculus  ", "  Books ", ListingCondition.New, 0, Price);

        // Assert
        listing.Title.Should().Be("Calculus");
        listing.Category.Should().Be("Books");
    }

    [Fact]
    public void Given_NoCreatedAt_When_Creating_Then_CreatedAtIsSet()
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var listing = new Listing(sellerId, "Calculus", "Books", ListingCondition.Good, 1, Price);

        // Assert
        listing.CreatedAt.Should().NotBe(default(DateTimeOffset));
    }

    [Fact]
    public void Given_ExplicitCreatedAt_When_Creating_Then_UsesIt()
    {
        // Arrange
        var createdAt = new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);

        // Act
        var listing = ListingBuilder.Draft(createdAt: createdAt);

        // Assert
        listing.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void Given_EmptySellerId_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var sellerId = Guid.Empty;

        // Act
        var act = () => new Listing(sellerId, "Calculus", "Books", ListingCondition.Good, 1, Price);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("SellerId cannot be empty.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Given_BlankTitle_When_Creating_Then_ThrowsArgumentException(string title)
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var act = () => new Listing(sellerId, title, "Books", ListingCondition.Good, 1, Price);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Title cannot be empty.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Given_BlankCategory_When_Creating_Then_ThrowsArgumentException(string category)
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var act = () => new Listing(sellerId, "Calculus", category, ListingCondition.Good, 1, Price);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Category cannot be empty.");
    }

    [Fact]
    public void Given_UndefinedCondition_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var condition = (ListingCondition)99;

        // Act
        var act = () => new Listing(sellerId, "Calculus", "Books", condition, 1, Price);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Condition is not valid.");
    }

    [Fact]
    public void Given_NegativeAge_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var act = () => new Listing(sellerId, "Calculus", "Books", ListingCondition.Good, -1, Price);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Product age cannot be negative.");
    }

    [Fact]
    public void Given_ZeroAge_When_Creating_Then_IsAccepted()
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var listing = new Listing(sellerId, "Calculus", "Books", ListingCondition.New, 0, Price);

        // Assert
        listing.AgeInMonths.Should().Be(0);
    }

    [Fact]
    public void Given_NullPrice_When_Creating_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var sellerId = Guid.NewGuid();

        // Act
        var act = () => new Listing(sellerId, "Calculus", "Books", ListingCondition.Good, 1, null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    // ---------- UpdateDetails ----------

    [Fact]
    public void Given_DraftListing_When_UpdatingDetails_Then_ChangesDetailsAndBumpsVersion()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        var newPrice = new Money(30m, "EUR");

        // Act
        listing.UpdateDetails("  Physics  ", " Science ", ListingCondition.Worn, 24, newPrice);

        // Assert
        listing.Title.Should().Be("Physics");
        listing.Category.Should().Be("Science");
        listing.Condition.Should().Be(ListingCondition.Worn);
        listing.AgeInMonths.Should().Be(24);
        listing.AskingPrice.Should().Be(newPrice);
        listing.Version.Should().Be(2);
    }

    [Fact]
    public void Given_SoldListing_When_UpdatingDetails_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var listing = ListingBuilder.Sold();

        // Act
        var act = () => listing.UpdateDetails("Physics", "Science", ListingCondition.Good, 1, Price);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Cannot update a sold listing.");
    }

    [Fact]
    public void Given_BlankTitle_When_UpdatingDetails_Then_ThrowsArgumentException()
    {
        // Arrange
        var listing = ListingBuilder.Draft();

        // Act
        var act = () => listing.UpdateDetails(" ", "Science", ListingCondition.Good, 1, Price);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Title cannot be empty.");
    }

    // ---------- Publish ----------

    [Fact]
    public void Given_DraftListing_When_Publishing_Then_BecomesActiveAndBumpsVersion()
    {
        // Arrange
        var listing = ListingBuilder.Draft();

        // Act
        listing.Publish();

        // Assert
        listing.Status.Should().Be(ListingStatus.Active);
        listing.Version.Should().Be(2);
    }

    [Theory]
    [InlineData(ListingStatus.Active)]
    [InlineData(ListingStatus.Reserved)]
    [InlineData(ListingStatus.Sold)]
    public void Given_NonDraftListing_When_Publishing_Then_ThrowsInvalidOperation(ListingStatus status)
    {
        // Arrange
        var listing = ListingBuilder.WithStatus(status);

        // Act
        var act = () => listing.Publish();

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Only draft listings can be published.");
    }

    // ---------- MarkAsReserved ----------

    [Fact]
    public void Given_ActiveListing_When_Reserving_Then_BecomesReservedAndBumpsVersion()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        var buyerId = Guid.NewGuid();

        // Act
        listing.MarkAsReserved(buyerId);

        // Assert
        listing.Status.Should().Be(ListingStatus.Reserved);
        listing.Version.Should().Be(3);
    }

    [Fact]
    public void Given_SellerAsBuyer_When_Reserving_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var listing = ListingBuilder.Active(sellerId);

        // Act
        var act = () => listing.MarkAsReserved(sellerId);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("A seller cannot reserve their own listing.");
    }

    [Fact]
    public void Given_SoldListing_When_Reserving_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var listing = ListingBuilder.Sold();

        // Act
        var act = () => listing.MarkAsReserved(Guid.NewGuid());

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("A sold listing cannot be reserved.");
    }

    [Theory]
    [InlineData(ListingStatus.Draft)]
    [InlineData(ListingStatus.Reserved)]
    public void Given_NonActiveListing_When_Reserving_Then_ThrowsInvalidOperation(ListingStatus status)
    {
        // Arrange
        var listing = ListingBuilder.WithStatus(status);

        // Act
        var act = () => listing.MarkAsReserved(Guid.NewGuid());

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Only active listings can be reserved.");
    }

    // ---------- ReleaseReservation ----------

    [Fact]
    public void Given_ReservedListing_When_ReleasingReservation_Then_BecomesActiveAgain()
    {
        // Arrange
        var listing = ListingBuilder.Reserved();

        // Act
        listing.ReleaseReservation();

        // Assert
        listing.Status.Should().Be(ListingStatus.Active);
        listing.Version.Should().Be(4);
    }

    [Theory]
    [InlineData(ListingStatus.Draft)]
    [InlineData(ListingStatus.Active)]
    [InlineData(ListingStatus.Sold)]
    public void Given_NonReservedListing_When_ReleasingReservation_Then_ThrowsInvalidOperation(ListingStatus status)
    {
        // Arrange
        var listing = ListingBuilder.WithStatus(status);

        // Act
        var act = () => listing.ReleaseReservation();

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Listing is not currently reserved.");
    }

    // ---------- ConfirmSale ----------

    [Fact]
    public void Given_ReservedListing_When_ConfirmingSale_Then_BecomesSold()
    {
        // Arrange
        var listing = ListingBuilder.Reserved();

        // Act
        listing.ConfirmSale();

        // Assert
        listing.Status.Should().Be(ListingStatus.Sold);
        listing.Version.Should().Be(4);
    }

    [Theory]
    [InlineData(ListingStatus.Draft)]
    [InlineData(ListingStatus.Active)]
    [InlineData(ListingStatus.Sold)]
    public void Given_NonReservedListing_When_ConfirmingSale_Then_ThrowsInvalidOperation(ListingStatus status)
    {
        // Arrange
        var listing = ListingBuilder.WithStatus(status);

        // Act
        var act = () => listing.ConfirmSale();

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Only reserved listings can be marked as sold.");
    }

    // ---------- Favorite links (internal: unreachable duplicate branch through the public API) ----------

    [Fact]
    public void Given_NewMember_When_AddingFavoriteLink_Then_ListingIsFavoritedByThatMember()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        var favorite = new FavoriteListing(Guid.NewGuid(), listing.Id);

        // Act
        listing.AddFavoriteLink(favorite);

        // Assert
        listing.FavoritedBy.Should().ContainSingle().Which.Should().BeSameAs(favorite);
    }

    [Fact]
    public void Given_MemberAlreadyLinked_When_AddingFavoriteLinkAgain_Then_KeepsSingleLink()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        var memberId = Guid.NewGuid();
        listing.AddFavoriteLink(new FavoriteListing(memberId, listing.Id));

        // Act
        listing.AddFavoriteLink(new FavoriteListing(memberId, listing.Id));

        // Assert
        listing.FavoritedBy.Should().HaveCount(1);
    }

    [Fact]
    public void Given_LinkedMember_When_RemovingFavoriteLink_Then_ListingHasNoFavorites()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        var memberId = Guid.NewGuid();
        listing.AddFavoriteLink(new FavoriteListing(memberId, listing.Id));

        // Act
        listing.RemoveFavoriteLink(memberId);

        // Assert
        listing.FavoritedBy.Should().BeEmpty();
    }
}
