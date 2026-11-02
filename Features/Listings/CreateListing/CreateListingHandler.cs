using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed class CreateListingHandler : ICommandHandler<CreateListingCommand, Result<CreateListingResponse>>
{
    private readonly IListingRepository _repository;
    private readonly IMemberRepository _members;
    private readonly TimeProvider _timeProvider;

    public CreateListingHandler(IListingRepository repository, IMemberRepository members, TimeProvider timeProvider)
    {
        _repository = repository;
        _members = members;
        _timeProvider = timeProvider;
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
                new Money(command.Price, command.Currency),
                _timeProvider.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Result<CreateListingResponse>.Validation(ex.Message);
        }

        if (_members.GetById(command.SellerId) is null)
            return Result<CreateListingResponse>.Validation("Seller not found.");

        if (!_repository.Add(listing))
            return Result<CreateListingResponse>.Conflict("A listing with this Id already exists.");

        return Result<CreateListingResponse>.Success(CreateListingResponse.From(listing));
    }
}
