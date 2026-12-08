namespace CampusMarket.Features.Chat.StartConversation;

public sealed record StartConversationCommand(Guid ListingId, Guid CurrentUserId);
