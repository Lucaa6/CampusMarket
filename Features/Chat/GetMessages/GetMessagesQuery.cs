namespace CampusMarket.Features.Chat.GetMessages;

public sealed record GetMessagesQuery(Guid ConversationId, Guid CurrentUserId, int PageSize, DateTimeOffset? Before);
