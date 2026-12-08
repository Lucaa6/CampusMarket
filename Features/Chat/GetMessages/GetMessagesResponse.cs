using CampusMarket.Domain.Chat;

namespace CampusMarket.Features.Chat.GetMessages;

public sealed record MessageItem(
    Guid Id,
    Guid SenderId,
    string Body,
    DateTimeOffset SentAt)
{
    public static MessageItem From(Message message) =>
        new(message.Id, message.SenderId, message.Body, message.SentAt);
}

public sealed record GetMessagesResponse(
    Guid ConversationId,
    int Count,
    IReadOnlyList<MessageItem> Messages);
