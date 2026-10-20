using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed record CreateListingRequest(
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal Price,
    string Currency = "RON");

public sealed record CreateListingResponse(
    Guid Id,
    Guid SellerId,
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    MoneyResponse AskingPrice,
    ListingStatus Status,
    int Version,
    DateTimeOffset CreatedAt)
{
    public static CreateListingResponse From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition, l.AgeInMonths,
        MoneyResponse.From(l.AskingPrice), l.Status, l.Version, l.CreatedAt);
}

public static class CreateListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", Handle).WithName("CreateListing");

    private static Results<Created<CreateListingResponse>, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        CreateListingRequest request,
        IListingRepository repository)
    {
        Listing listing;
        try
        {
            listing = new Listing(
                request.SellerId,
                request.Title,
                request.Category,
                request.Condition,
                request.AgeInMonths,
                new Money(request.Price, request.Currency));
        }
        catch (ArgumentException ex)
        {
            return ProblemResults.Invalid(ex.Message);
        }

        if (!repository.Add(listing))
            return ProblemResults.Conflict("A listing with this Id already exists.");

        return TypedResults.Created($"/api/listings/{listing.Id}", CreateListingResponse.From(listing));
    }
}
