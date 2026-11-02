using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.UpdateListing;

public sealed class UpdateListingHandler : ICommandHandler<UpdateListingCommand, Result<UpdateListingResponse>>
{
    private readonly IListingRepository _repository;

    public UpdateListingHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public Result<UpdateListingResponse> Handle(UpdateListingCommand command)
    {
        var listing = _repository.GetById(command.Id);
        if (listing is null)
            return Result<UpdateListingResponse>.NotFound("Listing not found.");

        try
        {
            listing.UpdateDetails(
                command.Title,
                command.Category,
                command.Condition,
                command.AgeInMonths,
                new Money(command.Price, command.Currency));
        }
        catch (ArgumentException ex)
        {
            return Result<UpdateListingResponse>.Validation(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<UpdateListingResponse>.Conflict(ex.Message);
        }

        try
        {
            if (!_repository.Update(listing))
                return Result<UpdateListingResponse>.NotFound("Listing was deleted concurrently.");
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<UpdateListingResponse>.Conflict(ex.Message);
        }

        return Result<UpdateListingResponse>.Success(UpdateListingResponse.From(listing));
    }
}
