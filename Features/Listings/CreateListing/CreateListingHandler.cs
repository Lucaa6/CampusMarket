using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.CreateListing;

public sealed class CreateListingHandler(
    IListingRepository repository,
    IMemberRepository members,
    TimeProvider timeProvider) : ICommandHandler<CreateListingCommand, Result<CreateListingResponse>>
{
    private readonly IListingRepository _repository = repository;
    private readonly IMemberRepository _members = members;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Result<CreateListingResponse>> HandleAsync(CreateListingCommand command, CancellationToken cancellationToken)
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
                _timeProvider.GetUtcNow(),
                command.ImageUrl);
        }
        catch (ArgumentException ex)
        {
            return Result<CreateListingResponse>.Validation(ex.Message);
        }

        if (await _members.GetByIdAsync(command.SellerId, cancellationToken) is null)
            return Result<CreateListingResponse>.Validation("Seller not found.");

        if (!await _repository.AddAsync(listing, cancellationToken))
            return Result<CreateListingResponse>.Conflict("A listing with this Id already exists.");

        return Result<CreateListingResponse>.Success(CreateListingResponse.From(listing));
    }
}
