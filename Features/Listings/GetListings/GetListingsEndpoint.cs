using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.GetListings;

/// <summary>Optional filters: /api/listings?category=books&amp;status=Active</summary>
public sealed record GetListingsRequest(string? Category, ListingStatus? Status);

public sealed record GetListingsItem(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    MoneyResponse AskingPrice,
    ListingStatus Status)
{
    public static GetListingsItem From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition,
        MoneyResponse.From(l.AskingPrice), l.Status);
}

public sealed record GetListingsResponse(int Count, IReadOnlyList<GetListingsItem> Items);

public static class GetListingsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", Handle).WithName("GetListings");

    private static Ok<GetListingsResponse> Handle(
        [AsParameters] GetListingsRequest request,
        IListingRepository repository)
    {
        IEnumerable<Listing> listings = repository.GetAll();

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var category = request.Category.Trim();
            listings = listings.Where(l => l.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (request.Status is { } status)
            listings = listings.Where(l => l.Status == status);

        var items = listings
            .OrderByDescending(l => l.CreatedAt)
            .Select(GetListingsItem.From)
            .ToList();

        return TypedResults.Ok(new GetListingsResponse(items.Count, items));
    }
}
