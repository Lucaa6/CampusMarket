using CampusMarket.Domain.Chat;

namespace CampusMarket.Features.Chat.GetMessages;

// „MessageDto" plat, așa cum îl așteaptă frontend-ul (câmp text = `content`).
public sealed record MessageItem(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string Content,
    DateTimeOffset SentAt)
{
    public static MessageItem From(Message message) =>
        new(message.Id, message.ConversationId, message.SenderId, message.Body, message.SentAt);
}

// Frontend-ul citește lista din câmpul `items`.
public sealed record GetMessagesResponse(IReadOnlyList<MessageItem> Items);
