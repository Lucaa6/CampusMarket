using CampusMarket.Domain.Chat;
using CampusMarket.Features.Chat.SendMessage;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Chat;

public sealed class SendMessageHandlerTests
{
    private readonly FakeChatRepository _chat = new();
    private readonly FakeClock _clock = new();
    private readonly SendMessageHandler _handler;

    private readonly Guid _buyerId = Guid.NewGuid();
    private readonly Guid _sellerId = Guid.NewGuid();
    private readonly Conversation _conversation;

    public SendMessageHandlerTests()
    {
        _handler = new SendMessageHandler(_chat, _clock);
        _conversation = new Conversation(Guid.NewGuid(), _buyerId, _sellerId, _clock.Now);
        _chat.Seed(_conversation);
    }

    [Fact]
    public async Task Given_ParticipantSends_When_Sending_Then_ReturnsSuccess()
    {
        var result = await _handler.HandleAsync(
            new SendMessageCommand(_conversation.Id, _buyerId, "Salut, mai e disponibil?"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Content.Should().Be("Salut, mai e disponibil?");
        result.Value.SenderId.Should().Be(_buyerId);
    }

    [Fact]
    public async Task Given_NonParticipantSends_When_Sending_Then_ReturnsForbidden()
    {
        var stranger = Guid.NewGuid();

        var result = await _handler.HandleAsync(
            new SendMessageCommand(_conversation.Id, stranger, "Hello"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Forbidden);
    }

    [Fact]
    public async Task Given_EmptyBody_When_Sending_Then_ReturnsValidation()
    {
        var result = await _handler.HandleAsync(
            new SendMessageCommand(_conversation.Id, _buyerId, "   "), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public async Task Given_UnknownConversation_When_Sending_Then_ReturnsNotFound()
    {
        var result = await _handler.HandleAsync(
            new SendMessageCommand(Guid.NewGuid(), _buyerId, "Hi"), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }
}
