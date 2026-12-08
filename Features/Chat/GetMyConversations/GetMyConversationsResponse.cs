namespace CampusMarket.Features.Chat.GetMyConversations;

public sealed record ConversationItem(
    Guid Id,
    Guid ListingId,
    string ListingTitle,
    Guid OtherMemberId,
    string OtherMemberName,
    bool CurrentUserIsBuyer,
    DateTimeOffset CreatedAt);

public sealed record GetMyConversationsResponse(
    int Count,
    IReadOnlyList<ConversationItem> Conversations);
