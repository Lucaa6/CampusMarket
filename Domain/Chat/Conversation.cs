namespace CampusMarket.Domain.Chat;

public sealed class Conversation
{
    private Conversation() { }
    private readonly List<Message> _messages = new();

    public Guid Id { get; private set; }
    public Guid ListingId { get; private set; }
    public Guid BuyerId { get; private set; }
    public Guid SellerId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public IReadOnlyList<Message> Messages => _messages.AsReadOnly();

    public Conversation(Guid listingId, Guid buyerId, Guid sellerId, DateTimeOffset createdAt)
    {
        if (listingId == Guid.Empty)
            throw new ArgumentException("ListingId cannot be empty.");
        if (buyerId == Guid.Empty)
            throw new ArgumentException("BuyerId cannot be empty.");
        if (sellerId == Guid.Empty)
            throw new ArgumentException("SellerId cannot be empty.");
        if (buyerId == sellerId)
            throw new ArgumentException("Buyer and seller cannot be the same person.");

        Id = Guid.NewGuid();
        ListingId = listingId;
        BuyerId = buyerId;
        SellerId = sellerId;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Returns true if the given member is a participant (buyer or seller) of this conversation.
    /// </summary>
    public bool IsParticipant(Guid memberId) =>
        memberId == BuyerId || memberId == SellerId;

    public Message AddMessage(Guid senderId, string body, DateTimeOffset sentAt)
    {
        if (!IsParticipant(senderId))
            throw new InvalidOperationException("Only participants can send messages in this conversation.");

        var message = new Message(Id, senderId, body, sentAt);
        _messages.Add(message);
        return message;
    }
}
