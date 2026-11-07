/*using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Domain.Members;

public sealed class MemberTests
{
    private readonly FakeClock _clock = new();

    // ---------- Constructor ----------

    [Fact]
    public void Given_PaddedNamesAndMixedCaseEmail_When_Creating_Then_NormalizesValues()
    {
        // Arrange
        var firstName = "  Ana ";
        var lastName = " Pop  ";
        var email = "  Ana.Pop@Campus.RO ";

        // Act
        var member = new Member(firstName, lastName, email);

        // Assert
        member.FirstName.Should().Be("Ana");
        member.LastName.Should().Be("Pop");
        member.Email.Should().Be("ana.pop@campus.ro");
        member.Id.Should().NotBeEmpty();
        member.Reservations.Should().BeEmpty();
        member.FavoriteListings.Should().BeEmpty();
    }

    [Fact]
    public void Given_NoRegisteredAt_When_Creating_Then_RegisteredAtIsSet()
    {
        // Arrange
        var email = "ana@campus.ro";

        // Act
        var member = new Member("Ana", "Pop", email);

        // Assert
        member.RegisteredAt.Should().NotBe(default(DateTimeOffset));
    }

    [Fact]
    public void Given_ExplicitRegisteredAt_When_Creating_Then_UsesIt()
    {
        // Arrange
        var registeredAt = _clock.Now;

        // Act
        var member = new Member("Ana", "Pop", "ana@campus.ro", registeredAt);

        // Assert
        member.RegisteredAt.Should().Be(registeredAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Given_BlankFirstName_When_Creating_Then_ThrowsArgumentException(string firstName)
    {
        // Arrange
        var email = "ana@campus.ro";

        // Act
        var act = () => new Member(firstName, "Pop", email);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("First name cannot be empty.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Given_BlankLastName_When_Creating_Then_ThrowsArgumentException(string lastName)
    {
        // Arrange
        var email = "ana@campus.ro";

        // Act
        var act = () => new Member("Ana", lastName, email);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Last name cannot be empty.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    public void Given_InvalidEmail_When_Creating_Then_ThrowsArgumentException(string email)
    {
        // Arrange
        var firstName = "Ana";

        // Act
        var act = () => new Member(firstName, "Pop", email);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("A valid email is required.");
    }

    // ---------- UpdateProfile ----------

    [Fact]
    public void Given_ValidProfile_When_Updating_Then_ChangesNormalizedValues()
    {
        // Arrange
        var member = MemberBuilder.Create();

        // Act
        member.UpdateProfile(" Maria ", " Ionescu ", " MARIA@Campus.ro ");

        // Assert
        member.FirstName.Should().Be("Maria");
        member.LastName.Should().Be("Ionescu");
        member.Email.Should().Be("maria@campus.ro");
    }

    [Fact]
    public void Given_InvalidProfile_When_Updating_Then_ThrowsArgumentException()
    {
        // Arrange
        var member = MemberBuilder.Create();

        // Act
        var act = () => member.UpdateProfile("Maria", "Ionescu", "invalid");

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("A valid email is required.");
    }

    // ---------- ReserveListing ----------

    [Fact]
    public void Given_ActiveListing_When_Reserving_Then_ReturnsActiveReservationExpiringIn48Hours()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();

        // Act
        var reservation = member.ReserveListing(listing, _clock.Now);

        // Assert
        reservation.BuyerId.Should().Be(member.Id);
        reservation.ListingId.Should().Be(listing.Id);
        reservation.Status.Should().Be(ReservationStatus.Active);
        reservation.ExpiresAt.Should().Be(_clock.Now.AddHours(48));
    }

    [Fact]
    public void Given_ActiveListing_When_Reserving_Then_ListingBecomesReservedAndMemberKeepsReservation()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();

        // Act
        var reservation = member.ReserveListing(listing, _clock.Now);

        // Assert
        listing.Status.Should().Be(ListingStatus.Reserved);
        member.Reservations.Should().ContainSingle().Which.Should().BeSameAs(reservation);
    }

    [Fact]
    public void Given_NullListing_When_Reserving_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var member = MemberBuilder.Create();

        // Act
        var act = () => member.ReserveListing(null!, _clock.Now);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Given_ThreeActiveReservations_When_ReservingFourth_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var member = MemberBuilder.Create();
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);

        // Act
        var act = () => member.ReserveListing(ListingBuilder.Active(), _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("A buyer can hold at most 3 active reservations.");
    }

    [Fact]
    public void Given_ThreeReservationsWithOneExpired_When_ReservingAnother_Then_Succeeds()
    {
        // Arrange
        var member = MemberBuilder.Create();
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);
        _clock.Advance(TimeSpan.FromHours(40));
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);
        _clock.Advance(TimeSpan.FromHours(10));

        // Act
        var reservation = member.ReserveListing(ListingBuilder.Active(), _clock.Now);

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Active);
        member.Reservations.Should().HaveCount(4);
    }

    [Fact]
    public void Given_OwnListing_When_Reserving_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active(sellerId: member.Id);

        // Act
        var act = () => member.ReserveListing(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("A seller cannot reserve their own listing.");
    }

    [Fact]
    public void Given_DraftListing_When_Reserving_Then_ThrowsAndKeepsNoReservation()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Draft();

        // Act
        var act = () => member.ReserveListing(listing, _clock.Now);

        // Assert
        act.Should().Throw<InvalidOperationException>();
        member.Reservations.Should().BeEmpty();
    }

    // ---------- Favorites ----------

    [Fact]
    public void Given_Listing_When_AddingFavorite_Then_BothSidesReferenceTheLink()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();

        // Act
        member.AddFavorite(listing);

        // Assert
        member.FavoriteListings.Should().ContainSingle().Which.ListingId.Should().Be(listing.Id);
        listing.FavoritedBy.Should().ContainSingle().Which.MemberId.Should().Be(member.Id);
    }

    [Fact]
    public void Given_ExplicitAddedAt_When_AddingFavorite_Then_FavoriteUsesIt()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();

        // Act
        member.AddFavorite(listing, _clock.Now);

        // Assert
        member.FavoriteListings.Single().AddedAt.Should().Be(_clock.Now);
    }

    [Fact]
    public void Given_AlreadyFavorited_When_AddingFavoriteAgain_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();
        member.AddFavorite(listing);

        // Act
        var act = () => member.AddFavorite(listing);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Listing is already in favorites.");
    }

    [Fact]
    public void Given_NullListing_When_AddingFavorite_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var member = MemberBuilder.Create();

        // Act
        var act = () => member.AddFavorite(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Given_FavoritedListing_When_RemovingFavorite_Then_BothSidesAreCleared()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();
        member.AddFavorite(listing);

        // Act
        member.RemoveFavorite(listing);

        // Assert
        member.FavoriteListings.Should().BeEmpty();
        listing.FavoritedBy.Should().BeEmpty();
    }

    [Fact]
    public void Given_NotFavoritedListing_When_RemovingFavorite_Then_ThrowsInvalidOperation()
    {
        // Arrange
        var member = MemberBuilder.Create();
        var listing = ListingBuilder.Active();

        // Act
        var act = () => member.RemoveFavorite(listing);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Listing was not found in favorites.");
    }

    [Fact]
    public void Given_NullListing_When_RemovingFavorite_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var member = MemberBuilder.Create();

        // Act
        var act = () => member.RemoveFavorite(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}
*/