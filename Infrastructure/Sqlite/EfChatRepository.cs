using CampusMarket.Domain.Chat;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class EfChatRepository : IChatRepository
{
    private readonly AppDbContext _db;

    public EfChatRepository(AppDbContext db) => _db = db;

    public async Task<bool> AddConversationAsync(Conversation conversation, CancellationToken cancellationToken = default)
    {
        if (await _db.Conversations.AnyAsync(c => c.Id == conversation.Id, cancellationToken))
            return false;

        await _db.Conversations.AddAsync(conversation, cancellationToken);
        await _db.SaveChangesOrConflictAsync(cancellationToken);
        return true;
    }

    public Task<Conversation?> GetConversationByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _db.Conversations.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public Task<Conversation?> FindConversationAsync(Guid listingId, Guid buyerId, CancellationToken cancellationToken = default)
    {
        return _db.Conversations.FirstOrDefaultAsync(
            c => c.ListingId == listingId && c.BuyerId == buyerId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Conversation>> GetConversationsByMemberIdAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        // Materialize then sort — SQLite cannot ORDER BY DateTimeOffset.
        return (await _db.Conversations
                .Where(c => c.BuyerId == memberId || c.SellerId == memberId)
                .ToListAsync(cancellationToken))
            .OrderByDescending(c => c.CreatedAt)
            .ToList();
    }

    public async Task AddMessageAsync(Message message, CancellationToken cancellationToken = default)
    {
        await _db.Messages.AddAsync(message, cancellationToken);
        await _db.SaveChangesOrConflictAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Message>> GetMessagesAsync(
        Guid conversationId,
        int pageSize,
        DateTimeOffset? before = null,
        CancellationToken cancellationToken = default)
    {
        // Materialize then filter/sort in memory (SQLite cannot ORDER BY DateTimeOffset).
        var all = await _db.Messages
            .Where(m => m.ConversationId == conversationId)
            .ToListAsync(cancellationToken);

        // Stable order with a tie-breaker on Id so messages sharing the same SentAt
        // are never skipped or duplicated across pages.
        var ordered = all
            .OrderBy(m => m.SentAt)
            .ThenBy(m => m.Id)
            .AsEnumerable();

        if (before.HasValue)
            ordered = ordered.Where(m => m.SentAt < before.Value);

        // Newest page of the (filtered) thread, returned in chronological order.
        return ordered.TakeLast(pageSize).ToList();
    }
}
