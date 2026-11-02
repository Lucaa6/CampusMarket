using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.GetListings;

public sealed class GetListingsHandler : IQueryHandler<GetListingsQuery, Result<GetListingsResponse>>
{
    private readonly IListingRepository _repository;

    public GetListingsHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public const int MaxPageSize = 100;

    public Result<GetListingsResponse> Handle(GetListingsQuery query)
    {
        if (query.PageNumber < 1)
            return Result<GetListingsResponse>.Validation("Page number must be at least 1.");

        if (query.PageSize < 1 || query.PageSize > MaxPageSize)
            return Result<GetListingsResponse>.Validation($"Page size must be between 1 and {MaxPageSize}.");

        var listings = _repository.GetAll(
            query.Category, 
            query.Status, 
            query.SearchTerm,
            query.Condition,
            query.PageNumber, 
            query.PageSize);


        var items = listings
            .Select(GetListingsItem.From)
            .ToList();
        
        return Result<GetListingsResponse>.Success(new GetListingsResponse(items.Count, items));
    }
}