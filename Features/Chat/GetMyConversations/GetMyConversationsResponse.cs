namespace CampusMarket.Features.Chat.GetMyConversations;

// „ConversationDto" așteptat de frontend. `lastMessage`/`lastMessageAt` vin din ultimul mesaj;
// `unreadCount` e momentan mereu 0 (backend-ul nu ține încă starea de „citit").
public sealed record ConversationItem(
    Guid Id,
    Guid ListingId,
    string ListingTitle,
    Guid OtherMemberId,
    string OtherMemberName,
    string? LastMessage,
    DateTimeOffset? LastMessageAt,
    int UnreadCount);

// Frontend-ul citește lista din câmpul `items`.
public sealed record GetMyConversationsResponse(IReadOnlyList<ConversationItem> Items);
