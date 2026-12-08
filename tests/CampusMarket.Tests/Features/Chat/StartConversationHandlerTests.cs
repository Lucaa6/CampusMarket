using CampusMarket.Features.Chat.StartConversation;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Chat;

public sealed class StartConversationHandlerTests
{
    private readonly FakeChatRepository _chat = new();
    private readonly FakeListingRepository _listings = new();
    private readonly FakeClock _clock = new();
    private readonly StartConversationHandler _handler;

    public StartConversationHandlerTests()
    {
        _handler = new StartConversationHandler(_chat, _listings, _clock);
    }

    [Fact]
    public async Task Given_BuyerAndSellerListing_When_Starting_Then_CreatesConversation()
    {
        var sellerId = Guid.NewGuid();
        var buyerId = Guid.NewGuid();
        var listing = ListingBuilder.Active(sellerId);
        await _listings.AddAsync(listing);

        var result = await _handler.HandleAsync(new StartConversationCommand(listing.Id, buyerId), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.BuyerId.Should().Be(buyerId);
        result.Value.SellerId.Should().Be(sellerId);
        result.Value.ListingId.Should().Be(listing.Id);
    }

    [Fact]
    public async Task Given_ExistingConversation_When_StartingAgain_Then_ReturnsSameOne()
    {
        var sellerId = Guid.NewGuid();
        var buyerId = Guid.NewGuid();
        var listing = ListingBuilder.Active(sellerId);
        await _listings.AddAsync(listing);

        var first = await _handler.HandleAsync(new StartConversationCommand(listing.Id, buyerId), CancellationToken.None);
        var second = await _handler.HandleAsync(new StartConversationCommand(listing.Id, buyerId), CancellationToken.None);

        second.IsSuccess.Should().BeTrue();
        second.Value!.Id.Should().Be(first.Value!.Id);
    }

    [Fact]
    public async Task Given_SellerStartsOnOwnListing_When_Starting_Then_ReturnsValidation()
    {
        var sellerId = Guid.NewGuid();
        var listing = ListingBuilder.Active(sellerId);
        await _listings.AddAsync(listing);

        var result = await _handler.HandleAsync(new StartConversationCommand(listing.Id, sellerId), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public async Task Given_UnknownListing_When_Starting_Then_ReturnsNotFound()
    {
        var result = await _handler.HandleAsync(new StartConversationCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }
}
