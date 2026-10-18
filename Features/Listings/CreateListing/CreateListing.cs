using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed record CreateListingCommand(
    Guid SellerId,
    string? Title,
    string? Category,
    ListingCondition Condition,
    int AgeInMonths,
    decimal AskingPrice,
    string? Currency);

public sealed class CreateListingHandler(IListingRepository listings, IMemberRepository members, TimeProvider clock)
    : IHandler<CreateListingCommand, ListingDto>
{
    public Result<ListingDto> Handle(CreateListingCommand command)
    {
        if (members.GetById(command.SellerId) is null)
            return Error.NotFound("member.not_found", "Seller not found.");

        if (!Enum.IsDefined(command.Condition))
            return Error.Validation("listing.invalid_condition", "Condition must be New, Good or Worn.");

        Listing listing;
        try
        {
            listing = new Listing(
                command.SellerId,
                command.Title ?? "",
                command.Category ?? "",
                command.Condition,
                command.AgeInMonths,
                new Money(command.AskingPrice, string.IsNullOrWhiteSpace(command.Currency) ? "RON" : command.Currency),
                clock.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Error.Validation("listing.invalid", ex.Message);
        }

        listings.Add(listing);
        return ListingDto.From(listing);
    }
}

public static class CreateListingEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/listings", (CreateListingCommand command, IHandler<CreateListingCommand, ListingDto> handler) =>
            handler.Handle(command).ToHttp(listing => Results.Created($"/api/listings/{listing.Id}", listing)));
}
