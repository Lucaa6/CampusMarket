using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.DeleteListing;

public sealed class DeleteListingHandler(IListingRepository repository) : ICommandHandler<DeleteListingCommand, Result>
{
    private readonly IListingRepository _repository = repository;

    public async Task<Result> HandleAsync(DeleteListingCommand command, CancellationToken cancellationToken)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken)
            ? Result.Success()
            : Result.NotFound("Listing not found.");
    }
}
