using CampusMarket.Features.Chat.GetMessages;
using CampusMarket.Features.Chat.GetMyConversations;
using CampusMarket.Features.Chat.SendMessage;
using CampusMarket.Features.Chat.StartConversation;

namespace CampusMarket.Features.Chat;

public static class ChatRouter
{
    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        // Every chat action requires an authenticated participant.
        var group = app.MapGroup("/api/v1/chat").WithTags("Chat").RequireAuthorization();

        StartConversationEndpoint.Map(group);
        GetMyConversationsEndpoint.Map(group);
        SendMessageEndpoint.Map(group);
        GetMessagesEndpoint.Map(group);

        return app;
    }
}
