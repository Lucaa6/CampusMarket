using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.AddFavorite;

public sealed class AddFavoriteHandler(
    IListingRepository listingRepository,
    IMemberRepository memberRepository) : ICommandHandler<AddFavoriteCommand, Result<AddFavoriteResponse>>
{
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly IMemberRepository _memberRepository = memberRepository;

    public async Task<Result<AddFavoriteResponse>> HandleAsync(AddFavoriteCommand command, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(command.ListingId, cancellationToken);
        if (listing is null)
            return Result<AddFavoriteResponse>.NotFound("Listing not found.");

        var member = await _memberRepository.GetByIdAsync(command.MemberId, cancellationToken);
        if (member is null)
            return Result<AddFavoriteResponse>.NotFound("Member not found.");

        try
        {
            member.AddFavorite(listing);
        }
        catch (InvalidOperationException ex)
        {
            // Already in favorites: treat as a conflict rather than a hard error.
            return Result<AddFavoriteResponse>.Conflict(ex.Message);
        }

        try
        {
            await _memberRepository.UpdateAsync(member, cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Result<AddFavoriteResponse>.Conflict("The favorite could not be saved due to a concurrent change.");
        }

        return Result<AddFavoriteResponse>.Success(new AddFavoriteResponse(listing.Id, member.Id));
    }
}
