using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.RemoveFavorite;

public sealed class RemoveFavoriteHandler(
    IListingRepository listingRepository,
    IMemberRepository memberRepository) : ICommandHandler<RemoveFavoriteCommand, Result>
{
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly IMemberRepository _memberRepository = memberRepository;

    public async Task<Result> HandleAsync(RemoveFavoriteCommand command, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(command.ListingId, cancellationToken);
        if (listing is null)
            return Result.NotFound("Listing not found.");

        var member = await _memberRepository.GetByIdAsync(command.MemberId, cancellationToken);
        if (member is null)
            return Result.NotFound("Member not found.");

        try
        {
            member.RemoveFavorite(listing);
        }
        catch (InvalidOperationException ex)
        {
            // Listing was not in favorites.
            return Result.NotFound(ex.Message);
        }

        try
        {
            await _memberRepository.UpdateAsync(member, cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Conflict("The favorite could not be removed due to a concurrent change.");
        }

        return Result.Success();
    }
}
