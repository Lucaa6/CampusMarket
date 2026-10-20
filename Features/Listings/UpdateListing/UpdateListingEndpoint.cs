using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Listings.UpdateListing;

public sealed record UpdateListingRequest(
    string Title,
    string Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal Price,
    string Currency = "RON");

public sealed record UpdateListingResponse(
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
    public static UpdateListingResponse From(Listing l) => new(
        l.Id, l.SellerId, l.Title, l.Category, l.Condition, l.AgeInMonths,
        MoneyResponse.From(l.AskingPrice), l.Status, l.Version, l.CreatedAt);
}

public static class UpdateListingEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPut("/{id:guid}", Handle).WithName("UpdateListing");

    private static Results<Ok<UpdateListingResponse>, NotFound, BadRequest<ProblemDetails>, Conflict<ProblemDetails>> Handle(
        Guid id,
        UpdateListingRequest request,
        IListingRepository repository)
    {
        var listing = repository.GetById(id);
        if (listing is null)
            return TypedResults.NotFound();

        try
        {
            listing.UpdateDetails(
                request.Title,
                request.Category,
                request.Condition,
                request.AgeInMonths,
                new Money(request.Price, request.Currency));
        }
        catch (ArgumentException ex)            // invalid data
        {
            return ProblemResults.Invalid(ex.Message);
        }
        catch (InvalidOperationException ex)    // state rule (e.g. sold listing)
        {
            return ProblemResults.Conflict(ex.Message);
        }

        if (!repository.Update(listing))
            return TypedResults.NotFound();     // deleted concurrently

        return TypedResults.Ok(UpdateListingResponse.From(listing));
    }
}
