using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.GetListings;

public sealed class GetListingsHandler(IListingRepository repository) : IQueryHandler<GetListingsQuery, Result<GetListingsResponse>>
{
    public const int MaxPageSize = 100;

    private readonly IListingRepository _repository = repository;

    public async Task<Result<GetListingsResponse>> HandleAsync(GetListingsQuery query, CancellationToken cancellationToken)
    {
        if (query.PageNumber < 1)
            return Result<GetListingsResponse>.Validation("Page number must be at least 1.");

        if (query.PageSize < 1 || query.PageSize > MaxPageSize)
            return Result<GetListingsResponse>.Validation($"Page size must be between 1 and {MaxPageSize}.");

        var listings = await _repository.GetAllAsync(
            query.Category,
            query.Status,
            query.SearchTerm,
            query.Condition,
            query.PageNumber,
            query.PageSize,
            cancellationToken);

        var items = listings
            .Select(GetListingsItem.From)
            .ToList();

        return Result<GetListingsResponse>.Success(new GetListingsResponse(items.Count, items));
    }
}
