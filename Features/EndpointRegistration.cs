using CampusMarket.Features.Ai.SuggestPrice;
using CampusMarket.Features.Listings.ConfirmSale;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Listings.GetListingById;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Listings.PublishListing;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Members.GetMyReservations;
using CampusMarket.Features.Reservations.CancelReservation;

namespace CampusMarket.Features;

public static class EndpointRegistration
{
    public static IEndpointRouteBuilder MapCampusMarketEndpoints(this IEndpointRouteBuilder app)
    {
        CreateMemberEndpoint.Map(app);
        GetMyReservationsEndpoint.Map(app);

        CreateListingEndpoint.Map(app);
        PublishListingEndpoint.Map(app);
        GetListingsEndpoint.Map(app);
        GetListingByIdEndpoint.Map(app);
        ReserveListingEndpoint.Map(app);
        ConfirmSaleEndpoint.Map(app);

        CancelReservationEndpoint.Map(app);

        SuggestPriceEndpoint.Map(app);

        return app;
    }
}
