namespace CampusMarket.Domain.Listings;

public interface IListingRepository
{
    Task<bool> AddAsync(Listing listing, CancellationToken cancellationToken = default);

    Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Listing>> GetAllAsync(
        string? category = null,
        ListingStatus? status = null,
        string? searchTerm = null,
        ListingCondition? condition = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Listing listing, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Listings a member marked as favorite, newest first. Used by GetMyFavorites.
    Task<IReadOnlyList<Listing>> GetFavoritesByMemberAsync(Guid memberId, CancellationToken cancellationToken = default);
}
