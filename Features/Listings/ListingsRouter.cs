using CampusMarket.Features.Listings.AddFavorite;
using CampusMarket.Features.Listings.ConfirmSale;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Listings.DeleteListing;
using CampusMarket.Features.Listings.GetListingById;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Listings.PublishListing;
using CampusMarket.Features.Listings.RemoveFavorite;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Features.Listings.UpdateListing;
using CampusMarket.Features.Listings.PriceSuggestion;

namespace CampusMarket.Features.Listings;

public static class ListingsRouter
{
    public static IEndpointRouteBuilder MapListingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/listings").WithTags("Listings");

        CreateListingEndpoint.Map(group);
        PublishListingEndpoint.Map(group);
        ListingByIdEndpoint.Map(group);
        ListingsEndpoint.Map(group);
        UpdateListingEndpoint.Map(group);
        DeleteListingEndpoint.Map(group);
        ReserveListingEndpoint.Map(group);
        ConfirmSaleEndpoint.Map(group);
        SuggestPriceEndpoint.Map(group);
        AddFavoriteEndpoint.Map(group);
        RemoveFavoriteEndpoint.Map(group);
        
        return app;
    }
}
