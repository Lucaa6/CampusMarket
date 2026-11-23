using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.GetListingById;

public sealed class GetListingByIdHandler(IListingRepository repository) : IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>>
{
    private readonly IListingRepository _repository = repository;

    public async Task<Result<GetListingByIdResponse>> HandleAsync(GetListingByIdQuery query, CancellationToken cancellationToken)
    {
        var listing = await _repository.GetByIdAsync(query.Id, cancellationToken);
        if (listing is null)
            return Result<GetListingByIdResponse>.NotFound("Listing not found.");

        return Result<GetListingByIdResponse>.Success(GetListingByIdResponse.From(listing));
    }
}
