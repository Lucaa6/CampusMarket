using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.PublishListing;

public sealed class PublishListingHandler : ICommandHandler<PublishListingCommand, Result<PublishListingResponse>>
{
    private readonly IListingRepository _repository;

    public PublishListingHandler(IListingRepository repository) => _repository = repository;

    public Result<PublishListingResponse> Handle(PublishListingCommand command)
    {
        var listing = _repository.GetById(command.Id);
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
            if (!_repository.Update(listing))
                return Result<PublishListingResponse>.NotFound("Listing was deleted.");
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<PublishListingResponse>.Conflict(ex.Message);
        }

        return Result<PublishListingResponse>.Success(PublishListingResponse.From(listing));
    }
}

