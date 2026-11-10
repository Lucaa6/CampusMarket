using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.ReserveListing;

public sealed class ReserveListingHandlerTests
{
    private readonly FakeListingRepository _listings = new();
    private readonly FakeMemberRepository _members = new();
    private readonly FakeReservationRepository _reservations = new();
    private readonly FakeClock _clock = new();
    private readonly ReserveListingHandler _handler;

    public ReserveListingHandlerTests()
    {
        _handler = new ReserveListingHandler(_listings, _members, _reservations, _clock);
    }

    // ---------- Happy path ----------

    [Fact]
    public void Given_ActiveListingAndEligibleBuyer_When_Reserving_Then_ReturnsSuccessAndStoresReservation()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _listings.Add(listing);
        var buyer = MemberBuilder.Create();
        _members.Add(buyer);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, buyer.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.ListingId.Should().Be(listing.Id);
        result.Value.BuyerId.Should().Be(buyer.Id);
        result.Value.Status.Should().Be(ReservationStatus.Active);
        _reservations.GetByListingId(listing.Id).Should().ContainSingle();
        _listings.GetById(listing.Id)!.Status.Should().Be(ListingStatus.Reserved);
    }

    // ---------- Not found ----------

    [Fact]
    public void Given_UnknownListing_When_Reserving_Then_ReturnsNotFound()
    {
        // Arrange
        var buyer = MemberBuilder.Create();
        _members.Add(buyer);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(Guid.NewGuid(), buyer.Id));

        // Assert
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }

    [Fact]
    public void Given_UnknownBuyer_When_Reserving_Then_ReturnsNotFound()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _listings.Add(listing);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, Guid.NewGuid()));

        // Assert
        result.Error.Should().Be(Error.NotFound("Buyer not found."));
    }

    // ---------- Business validations (Task 2) ----------

    [Fact]
    public void Given_SellerReservingOwnListing_When_Reserving_Then_ReturnsConflict()
    {
        // Arrange
        var buyer = MemberBuilder.Create();
        _members.Add(buyer);
        var listing = ListingBuilder.Active(sellerId: buyer.Id);
        _listings.Add(listing);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, buyer.Id));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A seller cannot reserve their own listing."));
    }

    [Fact]
    public void Given_DraftListing_When_Reserving_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        _listings.Add(listing);
        var buyer = MemberBuilder.Create();
        _members.Add(buyer);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, buyer.Id));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public void Given_BuyerWithThreeActiveReservations_When_ReservingFourth_Then_ReturnsConflict()
    {
        // Arrange
        var buyer = MemberBuilder.Create();
        buyer.ReserveListing(ListingBuilder.Active(), _clock.Now);
        buyer.ReserveListing(ListingBuilder.Active(), _clock.Now);
        buyer.ReserveListing(ListingBuilder.Active(), _clock.Now);
        _members.Add(buyer);
        var listing = ListingBuilder.Active();
        _listings.Add(listing);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, buyer.Id));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A buyer can hold at most 3 active reservations."));
    }

    // ---------- Optimistic concurrency (Task 1) ----------

    [Fact]
    public void Given_ConcurrentWriterWinsTheRace_When_Reserving_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        _listings.Add(listing);
        var buyer = MemberBuilder.Create();
        _members.Add(buyer);
        _listings.ThrowConflictOnUpdate = true;

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, buyer.Id));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("Another buyer reserved this listing concurrently."));
    }

    // ---------- On-the-spot overdue release (Task 3) ----------

    [Fact]
    public void Given_ListingHeldByOverdueReservation_When_NewBuyerReserves_Then_OldExpiresAndNewSucceeds()
    {
        // Arrange: a first buyer reserves, then the 48h window passes without a sale.
        var listing = ListingBuilder.Active();
        _listings.Add(listing);
        var firstBuyer = MemberBuilder.Create("first@campus.ro");
        var overdue = firstBuyer.ReserveListing(listing, _clock.Now);
        _members.Add(firstBuyer);
        _reservations.Add(overdue);
        _clock.Advance(TimeSpan.FromHours(49));

        var secondBuyer = MemberBuilder.Create("second@campus.ro");
        _members.Add(secondBuyer);

        // Act
        var result = _handler.Handle(new ReserveListingCommand(listing.Id, secondBuyer.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        _reservations.GetById(overdue.Id)!.Status.Should().Be(ReservationStatus.Expired);
        result.Value!.BuyerId.Should().Be(secondBuyer.Id);
        _listings.GetById(listing.Id)!.Status.Should().Be(ListingStatus.Reserved);
    }
}
