using CampusMarket.Features.Listings.ConfirmSale;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Listings.DeleteListing;
using CampusMarket.Features.Listings.GetListingById;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Listings.PublishListing;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Features.Listings.UpdateListing;
using CampusMarket.Features.Listings.SuggestedPrice;

namespace CampusMarket.Features.Listings;

public static class ListingsEndpoints
{
    public static IEndpointRouteBuilder MapListingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/listings").WithTags("Listings");

        CreateListingEndpoint.Map(group);
        PublishListingEndpoint.Map(group);
        GetListingByIdEndpoint.Map(group);
        GetListingsEndpoint.Map(group);
        UpdateListingEndpoint.Map(group);
        DeleteListingEndpoint.Map(group);
        ReserveListingEndpoint.Map(group);
        ConfirmSaleEndpoint.Map(group);
    
        SuggestedPriceEndpoint.Map(group);
        return app;
    }
}
