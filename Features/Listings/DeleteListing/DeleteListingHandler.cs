using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.DeleteListing;

public sealed class DeleteListingHandler : ICommandHandler<DeleteListingCommand, Result>
{
    private readonly IListingRepository _repository;

    public DeleteListingHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public Result Handle(DeleteListingCommand command)
    {
        return _repository.Delete(command.Id)
            ? Result.Success()
            : Result.NotFound("Listing not found.");
    }
}
