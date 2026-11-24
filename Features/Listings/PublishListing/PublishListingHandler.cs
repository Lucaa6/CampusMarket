using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.PublishListing;

public sealed class PublishListingHandler(IListingRepository repository) : ICommandHandler<PublishListingCommand, Result<PublishListingResponse>>
{
    private readonly IListingRepository _repository = repository;

    public async Task<Result<PublishListingResponse>> HandleAsync(PublishListingCommand command, CancellationToken cancellationToken)
    {
        var listing = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (listing is null)
            return Result<PublishListingResponse>.NotFound("Listing not found.");

        try
        {
            listing.Publish();
        }
        catch (InvalidOperationException ex)
        {
            return Result<PublishListingResponse>.Validation(ex.Message);
        }

        try
        {
            if (!await _repository.UpdateAsync(listing, cancellationToken))
                return Result<PublishListingResponse>.NotFound("Listing was deleted.");
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<PublishListingResponse>.Conflict(ex.Message);
        }

        return Result<PublishListingResponse>.Success(PublishListingResponse.From(listing));
    }
}
