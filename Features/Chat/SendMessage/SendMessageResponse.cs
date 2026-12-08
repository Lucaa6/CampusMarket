using CampusMarket.Domain.Chat;

namespace CampusMarket.Features.Chat.SendMessage;

// Forma „MessageDto" așteptată de frontend (câmpul text se numește `content`).
public sealed record SendMessageResponse(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string Content,
    DateTimeOffset SentAt)
{
    public static SendMessageResponse From(Message message) =>
        new(message.Id, message.ConversationId, message.SenderId, message.Body, message.SentAt);
}
