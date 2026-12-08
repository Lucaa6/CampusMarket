using CampusMarket.Features.Chat.GetMessages;
using CampusMarket.Features.Chat.GetMyConversations;
using CampusMarket.Features.Chat.SendMessage;
using CampusMarket.Features.Chat.StartConversation;

namespace CampusMarket.Features.Chat;

public static class ChatRouter
{
    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        // Rutele de chat stau direct sub /api/v1 (ca să se potrivească cu chatApi.ts din frontend):
        //   POST /api/v1/listings/{listingId}/conversations
        //   GET  /api/v1/conversations
        //   GET  /api/v1/conversations/{id}/messages
        //   POST /api/v1/conversations/{id}/messages
        // Toate cer un participant autentificat.
        var group = app.MapGroup("/api/v1").WithTags("Chat").RequireAuthorization();

        StartConversationEndpoint.Map(group);
        GetMyConversationsEndpoint.Map(group);
        SendMessageEndpoint.Map(group);
        GetMessagesEndpoint.Map(group);

        return app;
    }
}
