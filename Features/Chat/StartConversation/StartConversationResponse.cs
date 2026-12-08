using CampusMarket.Domain.Chat;

namespace CampusMarket.Features.Chat.StartConversation;

public sealed record StartConversationResponse(
    Guid Id,
    Guid ListingId,
    Guid BuyerId,
    Guid SellerId,
    DateTimeOffset CreatedAt)
{
    public static StartConversationResponse From(Conversation conversation) =>
        new(conversation.Id, conversation.ListingId, conversation.BuyerId, conversation.SellerId, conversation.CreatedAt);
}
