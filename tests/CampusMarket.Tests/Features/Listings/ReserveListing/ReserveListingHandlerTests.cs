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
    public async Task Given_ActiveListingAndEligibleBuyer_When_Reserving_Then_ReturnsSuccessAndStoresReservation()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);
        var buyer = MemberBuilder.Create();
        await _members.AddAsync(buyer);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, buyer.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.ListingId.Should().Be(listing.Id);
        result.Value.BuyerId.Should().Be(buyer.Id);
        result.Value.Status.Should().Be(ReservationStatus.Active);
        (await _reservations.GetByListingIdAsync(listing.Id)).Should().ContainSingle();
        (await _listings.GetByIdAsync(listing.Id))!.Status.Should().Be(ListingStatus.Reserved);
    }

    // ---------- Not found ----------

    [Fact]
    public async Task Given_UnknownListing_When_Reserving_Then_ReturnsNotFound()
    {
        // Arrange
        var buyer = MemberBuilder.Create();
        await _members.AddAsync(buyer);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(Guid.NewGuid(), buyer.Id), CancellationToken.None);

        // Assert
        result.Error.Should().Be(Error.NotFound("Listing not found."));
    }

    [Fact]
    public async Task Given_UnknownBuyer_When_Reserving_Then_ReturnsNotFound()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, Guid.NewGuid()), CancellationToken.None);

        // Assert
        result.Error.Should().Be(Error.NotFound("Buyer not found."));
    }

    // ---------- Business validations (Task 2) ----------

    [Fact]
    public async Task Given_SellerReservingOwnListing_When_Reserving_Then_ReturnsConflict()
    {
        // Arrange
        var buyer = MemberBuilder.Create();
        await _members.AddAsync(buyer);
        var listing = ListingBuilder.Active(sellerId: buyer.Id);
        await _listings.AddAsync(listing);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, buyer.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A seller cannot reserve their own listing."));
    }

    [Fact]
    public async Task Given_DraftListing_When_Reserving_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Draft();
        await _listings.AddAsync(listing);
        var buyer = MemberBuilder.Create();
        await _members.AddAsync(buyer);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, buyer.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public async Task Given_BuyerWithThreeActiveReservations_When_ReservingFourth_Then_ReturnsConflict()
    {
        // Arrange
        var buyer = MemberBuilder.Create();
        buyer.ReserveListing(ListingBuilder.Active(), _clock.Now);
        buyer.ReserveListing(ListingBuilder.Active(), _clock.Now);
        buyer.ReserveListing(ListingBuilder.Active(), _clock.Now);
        await _members.AddAsync(buyer);
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, buyer.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A buyer can hold at most 3 active reservations."));
    }

    // ---------- Optimistic concurrency (Task 1) ----------

    [Fact]
    public async Task Given_ConcurrentWriterWinsTheRace_When_Reserving_Then_ReturnsConflict()
    {
        // Arrange
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);
        var buyer = MemberBuilder.Create();
        await _members.AddAsync(buyer);
        _listings.ThrowConflictOnUpdate = true;

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, buyer.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("Another buyer reserved this listing concurrently."));
    }

    // ---------- On-the-spot overdue release (Task 3) ----------

    [Fact]
    public async Task Given_ListingHeldByOverdueReservation_When_NewBuyerReserves_Then_OldExpiresAndNewSucceeds()
    {
        // Arrange: a first buyer reserves, then the 48h window passes without a sale.
        var listing = ListingBuilder.Active();
        await _listings.AddAsync(listing);
        var firstBuyer = MemberBuilder.Create("first@campus.ro");
        var overdue = firstBuyer.ReserveListing(listing, _clock.Now);
        await _members.AddAsync(firstBuyer);
        await _reservations.AddAsync(overdue);
        _clock.Advance(TimeSpan.FromHours(49));

        var secondBuyer = MemberBuilder.Create("second@campus.ro");
        await _members.AddAsync(secondBuyer);

        // Act
        var result = await _handler.HandleAsync(new ReserveListingCommand(listing.Id, secondBuyer.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        (await _reservations.GetByIdAsync(overdue.Id))!.Status.Should().Be(ReservationStatus.Expired);
        result.Value!.BuyerId.Should().Be(secondBuyer.Id);
        (await _listings.GetByIdAsync(listing.Id))!.Status.Should().Be(ListingStatus.Reserved);
    }
}
