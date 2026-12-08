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
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Members.DeleteMember;
using CampusMarket.Features.Members.GetMemberById;
using CampusMarket.Features.Members.GetMembers;
using CampusMarket.Features.Members.GetMyFavorites;
using CampusMarket.Features.Members.GetMyReservations;
using CampusMarket.Features.Members.UpdateMember;
using CampusMarket.Features.Reservations.CancelReservation;
using CampusMarket.Features.Reservations.ExpireReservations;
using CampusMarket.Features.Members.Login;
using CampusMarket.Features.Chat.StartConversation;
using CampusMarket.Features.Chat.SendMessage;
using CampusMarket.Features.Chat.GetMessages;
using CampusMarket.Features.Chat.GetMyConversations;

namespace CampusMarket.Features.Shared;

public static class CqrsExtensions
{
    public static IServiceCollection AddCqrsHandlers(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateListingCommand, Result<CreateListingResponse>>, CreateListingHandler>();
        services.AddScoped<ICommandHandler<PublishListingCommand, Result<PublishListingResponse>>, PublishListingHandler>();
        services.AddScoped<IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>>, GetListingByIdHandler>();
        services.AddScoped<IQueryHandler<GetListingsQuery, Result<GetListingsResponse>>, GetListingsHandler>();
        services.AddScoped<ICommandHandler<UpdateListingCommand, Result<UpdateListingResponse>>, UpdateListingHandler>();
        services.AddScoped<ICommandHandler<DeleteListingCommand, Result>, DeleteListingHandler>();
        services.AddScoped<ICommandHandler<ReserveListingCommand, Result<ReserveListingResponse>>, ReserveListingHandler>();
        services.AddScoped<ICommandHandler<ConfirmSaleCommand, Result<ConfirmSaleResponse>>, ConfirmSaleHandler>();
        services.AddScoped<IQueryHandler<SuggestPriceQuery, Result<SuggestPriceResponse>>, SuggestPriceHandler>();
        services.AddScoped<ICommandHandler<AddFavoriteCommand, Result<AddFavoriteResponse>>, AddFavoriteHandler>();
        services.AddScoped<ICommandHandler<RemoveFavoriteCommand, Result>, RemoveFavoriteHandler>();

        services.AddScoped<ICommandHandler<CreateMemberCommand, Result<CreateMemberResponse>>, CreateMemberHandler>();
        services.AddScoped<IQueryHandler<GetMemberByIdQuery, Result<GetMemberByIdResponse>>, GetMemberByIdHandler>();
        services.AddScoped<IQueryHandler<GetMembersQuery, Result<GetMembersResponse>>, GetMembersHandler>();
        services.AddScoped<ICommandHandler<UpdateMemberCommand, Result<UpdateMemberResponse>>, UpdateMemberHandler>();
        services.AddScoped<ICommandHandler<DeleteMemberCommand, Result>, DeleteMemberHandler>();
        services.AddScoped<IQueryHandler<GetMyReservationsQuery, Result<GetMyReservationsResponse>>, GetMyReservationsHandler>();
        services.AddScoped<IQueryHandler<GetMyFavoritesQuery, Result<GetMyFavoritesResponse>>, GetMyFavoritesHandler>();

        services.AddScoped<ICommandHandler<CancelReservationCommand, Result<CancelReservationResponse>>, CancelReservationHandler>();
        services.AddScoped<ICommandHandler<ExpireReservationsCommand, Result<ExpireReservationsResponse>>, ExpireReservationsHandler>();
        
        services.AddScoped<ICommandHandler<LoginCommand, Result<LoginResponse>>, LoginHandler>();

        services.AddScoped<ICommandHandler<StartConversationCommand, Result<StartConversationResponse>>, StartConversationHandler>();
        services.AddScoped<ICommandHandler<SendMessageCommand, Result<SendMessageResponse>>, SendMessageHandler>();
        services.AddScoped<IQueryHandler<GetMessagesQuery, Result<GetMessagesResponse>>, GetMessagesHandler>();
        services.AddScoped<IQueryHandler<GetMyConversationsQuery, Result<GetMyConversationsResponse>>, GetMyConversationsHandler>();

        return services;
    }
}
