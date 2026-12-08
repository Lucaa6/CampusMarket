namespace CampusMarket.Domain.Chat;

public interface IChatRepository
{
    Task<bool> AddConversationAsync(Conversation conversation, CancellationToken cancellationToken = default);
    Task<Conversation?> GetConversationByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the existing conversation between a buyer and a seller for a specific listing.
    /// </summary>
    Task<Conversation?> FindConversationAsync(Guid listingId, Guid buyerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all conversations where the given member is either buyer or seller, ordered by newest first.
    /// </summary>
    Task<IReadOnlyList<Conversation>> GetConversationsByMemberIdAsync(Guid memberId, CancellationToken cancellationToken = default);

    Task AddMessageAsync(Message message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns messages for a conversation, ordered by SentAt ascending, with cursor-based pagination.
    /// </summary>
    Task<IReadOnlyList<Message>> GetMessagesAsync(Guid conversationId, int pageSize, DateTimeOffset? before = null, CancellationToken cancellationToken = default);
}
