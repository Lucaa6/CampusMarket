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

    public Result<GetListingsResponse> Handle(GetListingsQuery query)
    {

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