using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed class CreateListingHandler : ICommandHandler<CreateListingCommand, Result<CreateListingResponse>>
{
    private readonly IListingRepository _repository;

    public CreateListingHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public Result<CreateListingResponse> Handle(CreateListingCommand command)
    {
        Listing listing;
        try
        {
            listing = new Listing(
                command.SellerId,
                command.Title,
                command.Category,
                command.Condition,
                command.AgeInMonths,
                new Money(command.Price, command.Currency));
        }
        catch (ArgumentException ex)
        {
            return Result<CreateListingResponse>.Validation(ex.Message);
        }

        if (!_repository.Add(listing))
            return Result<CreateListingResponse>.Conflict("A listing with this Id already exists.");

        return Result<CreateListingResponse>.Success(CreateListingResponse.From(listing));
    }
}
