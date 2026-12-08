using CampusMarket.Domain.Chat;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Chat.StartConversation;

/// <summary>
/// Returns the existing conversation between the current user (buyer) and the seller of a
/// listing, or creates one. A seller cannot open a conversation against their own listing.
/// </summary>
public sealed class StartConversationHandler(
    IChatRepository chatRepository,
    IListingRepository listingRepository,
    TimeProvider timeProvider) : ICommandHandler<StartConversationCommand, Result<StartConversationResponse>>
{
    private readonly IChatRepository _chatRepository = chatRepository;
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Result<StartConversationResponse>> HandleAsync(StartConversationCommand command, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(command.ListingId, cancellationToken);
        if (listing is null)
            return Result<StartConversationResponse>.NotFound("Listing not found.");

        // The buyer is the current user; the seller is the listing owner.
        if (listing.SellerId == command.CurrentUserId)
            return Result<StartConversationResponse>.Validation("You cannot start a conversation about your own listing.");

        var existing = await _chatRepository.FindConversationAsync(command.ListingId, command.CurrentUserId, cancellationToken);
        if (existing is not null)
            return Result<StartConversationResponse>.Success(StartConversationResponse.From(existing));

        Conversation conversation;
        try
        {
            conversation = new Conversation(listing.Id, command.CurrentUserId, listing.SellerId, _timeProvider.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Result<StartConversationResponse>.Validation(ex.Message);
        }

        await _chatRepository.AddConversationAsync(conversation, cancellationToken);

        return Result<StartConversationResponse>.Success(StartConversationResponse.From(conversation));
    }
}
