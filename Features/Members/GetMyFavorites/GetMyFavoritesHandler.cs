using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMyFavorites;

public sealed class GetMyFavoritesHandler(
    IMemberRepository memberRepository,
    IListingRepository listingRepository) : IQueryHandler<GetMyFavoritesQuery, Result<GetMyFavoritesResponse>>
{
    private readonly IMemberRepository _memberRepository = memberRepository;
    private readonly IListingRepository _listingRepository = listingRepository;

    public async Task<Result<GetMyFavoritesResponse>> HandleAsync(GetMyFavoritesQuery query, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(query.MemberId, cancellationToken);
        if (member is null)
            return Result<GetMyFavoritesResponse>.NotFound("Member not found.");

        var listings = await _listingRepository.GetFavoritesByMemberAsync(query.MemberId, cancellationToken);
        var items = listings.Select(FavoriteItem.From).ToList();

        return Result<GetMyFavoritesResponse>.Success(new GetMyFavoritesResponse(items.Count, items));
    }
}
