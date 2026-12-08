namespace CampusMarket.Features.Chat.StartConversation;

// Frontend-ul așteaptă doar id-ul conversației.
public sealed record StartConversationResponse(Guid ConversationId)
{
    public static StartConversationResponse From(CampusMarket.Domain.Chat.Conversation conversation) =>
        new(conversation.Id);
}
