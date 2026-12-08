using CampusMarket.Domain.Chat;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Chat.GetMyConversations;

/// <summary>
/// Lists every conversation the current user takes part in, enriched with the listing title
/// and the display name of the other participant, so the UI can render a conversation list.
/// </summary>
public sealed class GetMyConversationsHandler(
    IChatRepository chatRepository,
    IListingRepository listingRepository,
    IMemberRepository memberRepository) : IQueryHandler<GetMyConversationsQuery, Result<GetMyConversationsResponse>>
{
    private readonly IChatRepository _chatRepository = chatRepository;
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly IMemberRepository _memberRepository = memberRepository;

    public async Task<Result<GetMyConversationsResponse>> HandleAsync(GetMyConversationsQuery query, CancellationToken cancellationToken)
    {
        var conversations = await _chatRepository.GetConversationsByMemberIdAsync(query.CurrentUserId, cancellationToken);

        var items = new List<ConversationItem>(conversations.Count);
        foreach (var conversation in conversations)
        {
            var listing = await _listingRepository.GetByIdAsync(conversation.ListingId, cancellationToken);

            var otherMemberId = conversation.BuyerId == query.CurrentUserId
                ? conversation.SellerId
                : conversation.BuyerId;
            var otherMember = await _memberRepository.GetByIdAsync(otherMemberId, cancellationToken);

            var otherName = otherMember is null
                ? "Unknown user"
                : $"{otherMember.FirstName} {otherMember.LastName}".Trim();

            // Ultimul mesaj din fir pentru previzualizarea din lista de conversații.
            var lastMessages = await _chatRepository.GetMessagesAsync(conversation.Id, 1, null, cancellationToken);
            var last = lastMessages.Count > 0 ? lastMessages[^1] : null;

            items.Add(new ConversationItem(
                conversation.Id,
                conversation.ListingId,
                listing?.Title ?? "Deleted listing",
                otherMemberId,
                otherName,
                last?.Body,
                last?.SentAt,
                UnreadCount: 0));
        }

        return Result<GetMyConversationsResponse>.Success(new GetMyConversationsResponse(items));
    }
}
