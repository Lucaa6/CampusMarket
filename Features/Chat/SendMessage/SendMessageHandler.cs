using CampusMarket.Domain.Chat;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Chat.SendMessage;

public sealed class SendMessageHandler(
    IChatRepository chatRepository,
    TimeProvider timeProvider) : ICommandHandler<SendMessageCommand, Result<SendMessageResponse>>
{
    private readonly IChatRepository _chatRepository = chatRepository;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Result<SendMessageResponse>> HandleAsync(SendMessageCommand command, CancellationToken cancellationToken)
    {
        var conversation = await _chatRepository.GetConversationByIdAsync(command.ConversationId, cancellationToken);
        if (conversation is null)
            return Result<SendMessageResponse>.NotFound("Conversation not found.");

        // Only a participant (buyer or seller) may post into the conversation.
        if (!conversation.IsParticipant(command.SenderId))
            return Result<SendMessageResponse>.Forbidden("You are not a participant in this conversation.");

        Message message;
        try
        {
            message = conversation.AddMessage(command.SenderId, command.Content, _timeProvider.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Result<SendMessageResponse>.Validation(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<SendMessageResponse>.Forbidden(ex.Message);
        }

        await _chatRepository.AddMessageAsync(message, cancellationToken);

        return Result<SendMessageResponse>.Success(SendMessageResponse.From(message));
    }
}
