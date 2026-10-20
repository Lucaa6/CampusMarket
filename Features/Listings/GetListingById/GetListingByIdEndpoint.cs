using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Listings.GetListingById;

public sealed record GetListingByIdResponse(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    MoneyResponse AskingPrice,
    ListingStatus Status,
    int Version,
    DateTimeOffset CreatedAt,
    int FavoritedByCount)
{
    public static GetListingByIdResponse From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition, l.AgeInMonths,
        MoneyResponse.From(l.AskingPrice), l.Status, l.Version, l.CreatedAt,
        l.FavoritedBy.Count);
}

public static class GetListingByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", Handle).WithName("GetListingById");

    private static Results<Ok<GetListingByIdResponse>, NotFound> Handle(
        Guid id,
        IListingRepository repository)
    {
        var listing = repository.GetById(id);

        return listing is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(GetListingByIdResponse.From(listing));
    }
}
