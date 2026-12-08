using CampusMarket.Domain.Chat;

namespace CampusMarket.Features.Chat.SendMessage;

public sealed record SendMessageResponse(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string Body,
    DateTimeOffset SentAt)
{
    public static SendMessageResponse From(Message message) =>
        new(message.Id, message.ConversationId, message.SenderId, message.Body, message.SentAt);
}
