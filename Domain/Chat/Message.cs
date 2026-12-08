namespace CampusMarket.Domain.Chat;

public sealed class Message
{
    private Message() { }

    public Guid Id { get; private set; }
    public Guid ConversationId { get; private set; }
    public Guid SenderId { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public DateTimeOffset SentAt { get; private set; }

    public Message(Guid conversationId, Guid senderId, string body, DateTimeOffset sentAt)
    {
        if (conversationId == Guid.Empty)
            throw new ArgumentException("ConversationId cannot be empty.");
        if (senderId == Guid.Empty)
            throw new ArgumentException("SenderId cannot be empty.");
        if (string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Message body cannot be empty.");

        Id = Guid.NewGuid();
        ConversationId = conversationId;
        SenderId = senderId;
        Body = body.Trim();
        SentAt = sentAt;
    }
}
