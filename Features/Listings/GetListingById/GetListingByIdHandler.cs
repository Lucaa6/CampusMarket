using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.GetListingById;

public sealed class GetListingByIdHandler : IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>>
{
    private readonly IListingRepository _repository;

    public GetListingByIdHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public Result<GetListingByIdResponse> Handle(GetListingByIdQuery query)
    {
        var listing = _repository.GetById(query.Id);
        if (listing is null)
            return Result<GetListingByIdResponse>.NotFound("Listing not found.");

        return Result<GetListingByIdResponse>.Success(GetListingByIdResponse.From(listing));
    }
}
