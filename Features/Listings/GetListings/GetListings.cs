using CampusMarket.Common;
using CampusMarket.Domain.Listings;

namespace CampusMarket.Features.Listings.GetListings;

public sealed record GetListingsQuery(string? Category, decimal? MinPrice, decimal? MaxPrice, int Page = 1, int PageSize = 20);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public sealed class GetListingsHandler(IListingRepository listings)
    : IHandler<GetListingsQuery, PagedResult<ListingDto>>
{
    public const int MaxPageSize = 100;

    public Result<PagedResult<ListingDto>> Handle(GetListingsQuery query)
    {
        if (query.Page < 1)
            return Error.Validation("paging.invalid_page", "Page must be 1 or greater.");

        if (query.PageSize is < 1 or > MaxPageSize)
            return Error.Validation("paging.invalid_page_size", $"PageSize must be between 1 and {MaxPageSize}.");

        if (query.MinPrice is < 0 || query.MaxPrice is < 0)
            return Error.Validation("filter.invalid_price", "Prices cannot be negative.");

        if (query.MinPrice > query.MaxPrice)
            return Error.Validation("filter.invalid_price_range", "MinPrice cannot be greater than MaxPrice.");

        var category = query.Category?.Trim();

        var matching = listings.GetAll()
            .Where(l => l.Status == ListingStatus.Active)
            .Where(l => string.IsNullOrEmpty(category) || string.Equals(l.Category, category, StringComparison.OrdinalIgnoreCase))
            .Where(l => query.MinPrice is null || l.AskingPrice.Amount >= query.MinPrice)
            .Where(l => query.MaxPrice is null || l.AskingPrice.Amount <= query.MaxPrice)
            .OrderByDescending(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .ToList();

        var items = matching
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(ListingDto.From)
            .ToList();

        var totalPages = (int)Math.Ceiling(matching.Count / (double)query.PageSize);
        return new PagedResult<ListingDto>(items, query.Page, query.PageSize, matching.Count, totalPages);
    }
}

public static class GetListingsEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/api/listings",
            ([AsParameters] GetListingsQuery query, IHandler<GetListingsQuery, PagedResult<ListingDto>> handler) =>
                handler.Handle(query).ToHttp());
}
