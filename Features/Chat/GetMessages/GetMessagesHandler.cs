using CampusMarket.Domain.Chat;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Chat.GetMessages;

public sealed class GetMessagesHandler(
    IChatRepository chatRepository) : IQueryHandler<GetMessagesQuery, Result<GetMessagesResponse>>
{
    private readonly IChatRepository _chatRepository = chatRepository;

    public async Task<Result<GetMessagesResponse>> HandleAsync(GetMessagesQuery query, CancellationToken cancellationToken)
    {
        var conversation = await _chatRepository.GetConversationByIdAsync(query.ConversationId, cancellationToken);
        if (conversation is null)
            return Result<GetMessagesResponse>.NotFound("Conversation not found.");

        // Only participants may read the thread.
        if (!conversation.IsParticipant(query.CurrentUserId))
            return Result<GetMessagesResponse>.Forbidden("You are not a participant in this conversation.");

        var messages = await _chatRepository.GetMessagesAsync(query.ConversationId, query.PageSize, query.Before, cancellationToken);
        var items = messages.Select(MessageItem.From).ToList();

        return Result<GetMessagesResponse>.Success(new GetMessagesResponse(query.ConversationId, items.Count, items));
    }
}
