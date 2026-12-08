using CampusMarket.Domain.Chat;

namespace CampusMarket.Tests.Fakes;

public sealed class FakeChatRepository : IChatRepository
{
    private readonly Dictionary<Guid, Conversation> _conversations = new();
    private readonly List<Message> _messages = new();

    public Task<bool> AddConversationAsync(Conversation conversation, CancellationToken cancellationToken = default)
    {
        if (_conversations.ContainsKey(conversation.Id))
            return Task.FromResult(false);

        _conversations[conversation.Id] = conversation;
        return Task.FromResult(true);
    }

    public Task<Conversation?> GetConversationByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_conversations.GetValueOrDefault(id));

    public Task<Conversation?> FindConversationAsync(Guid listingId, Guid buyerId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_conversations.Values.FirstOrDefault(c => c.ListingId == listingId && c.BuyerId == buyerId));

    public Task<IReadOnlyList<Conversation>> GetConversationsByMemberIdAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Conversation> items = _conversations.Values
            .Where(c => c.BuyerId == memberId || c.SellerId == memberId)
            .OrderByDescending(c => c.CreatedAt)
            .ToList();
        return Task.FromResult(items);
    }

    public Task AddMessageAsync(Message message, CancellationToken cancellationToken = default)
    {
        _messages.Add(message);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Message>> GetMessagesAsync(Guid conversationId, int pageSize, DateTimeOffset? before = null, CancellationToken cancellationToken = default)
    {
        var query = _messages.Where(m => m.ConversationId == conversationId);
        if (before.HasValue)
            query = query.Where(m => m.SentAt < before.Value);

        IReadOnlyList<Message> items = query
            .OrderBy(m => m.SentAt)
            .TakeLast(pageSize)
            .ToList();
        return Task.FromResult(items);
    }

    // Test helper: seed a conversation directly.
    public void Seed(Conversation conversation) => _conversations[conversation.Id] = conversation;
}
