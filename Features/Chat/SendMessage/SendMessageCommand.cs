namespace CampusMarket.Features.Chat.SendMessage;

public sealed record SendMessageCommand(Guid ConversationId, Guid SenderId, string Content);
