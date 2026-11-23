using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.UpdateListing;

public sealed class UpdateListingHandler(IListingRepository repository) : ICommandHandler<UpdateListingCommand, Result<UpdateListingResponse>>
{
    private readonly IListingRepository _repository = repository;

    public async Task<Result<UpdateListingResponse>> HandleAsync(UpdateListingCommand command, CancellationToken cancellationToken)
    {
        var listing = await _repository.GetByIdAsync(command.Id, cancellationToken);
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
            if (!await _repository.UpdateAsync(listing, cancellationToken))
                return Result<UpdateListingResponse>.NotFound("Listing was deleted concurrently.");
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<UpdateListingResponse>.Conflict(ex.Message);
        }

        return Result<UpdateListingResponse>.Success(UpdateListingResponse.From(listing));
    }
}
