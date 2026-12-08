using CampusMarket.Domain.Chat;
using CampusMarket.Features.Chat.GetMessages;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Chat;

public sealed class GetMessagesHandlerTests
{
    private readonly FakeChatRepository _chat = new();
    private readonly FakeClock _clock = new();
    private readonly GetMessagesHandler _handler;

    private readonly Guid _buyerId = Guid.NewGuid();
    private readonly Guid _sellerId = Guid.NewGuid();
    private readonly Conversation _conversation;

    public GetMessagesHandlerTests()
    {
        _handler = new GetMessagesHandler(_chat);
        _conversation = new Conversation(Guid.NewGuid(), _buyerId, _sellerId, _clock.Now);
        _chat.Seed(_conversation);
    }

    [Fact]
    public async Task Given_ParticipantReads_When_MessagesExist_Then_ReturnsThemInOrder()
    {
        await _chat.AddMessageAsync(_conversation.AddMessage(_buyerId, "primul", _clock.Now));
        _clock.Advance(TimeSpan.FromMinutes(1));
        await _chat.AddMessageAsync(_conversation.AddMessage(_sellerId, "al doilea", _clock.Now));

        var result = await _handler.HandleAsync(
            new GetMessagesQuery(_conversation.Id, _buyerId, 50, null), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Messages.Select(m => m.Body).Should().ContainInOrder("primul", "al doilea");
    }

    [Fact]
    public async Task Given_NonParticipantReads_When_Reading_Then_ReturnsForbidden()
    {
        var stranger = Guid.NewGuid();

        var result = await _handler.HandleAsync(
            new GetMessagesQuery(_conversation.Id, stranger, 50, null), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.Forbidden);
    }

    [Fact]
    public async Task Given_UnknownConversation_When_Reading_Then_ReturnsNotFound()
    {
        var result = await _handler.HandleAsync(
            new GetMessagesQuery(Guid.NewGuid(), _buyerId, 50, null), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }
}
