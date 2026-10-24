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
        IEnumerable<Listing> listings = _repository.GetAll();

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var category = query.Category.Trim();
            listings = listings.Where(l => l.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (query.Status is { } status)
            listings = listings.Where(l => l.Status == status);

        var items = listings
            .OrderByDescending(l => l.CreatedAt)
            .Select(GetListingsItem.From)
            .ToList();

        return Result<GetListingsResponse>.Success(new GetListingsResponse(items.Count, items));
    }
}
