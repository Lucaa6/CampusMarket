using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Listings.DeleteListing;
using CampusMarket.Features.Listings.GetListingById;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Listings.UpdateListing;
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Members.DeleteMember;
using CampusMarket.Features.Members.GetMemberById;
using CampusMarket.Features.Members.GetMembers;
using CampusMarket.Features.Members.UpdateMember;

namespace CampusMarket.Features.Shared;

public static class CqrsExtensions
{
    public static IServiceCollection AddCqrsHandlers(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateListingCommand, Result<CreateListingResponse>>, CreateListingHandler>();
        services.AddScoped<IQueryHandler<GetListingByIdQuery, Result<GetListingByIdResponse>>, GetListingByIdHandler>();
        services.AddScoped<IQueryHandler<GetListingsQuery, Result<GetListingsResponse>>, GetListingsHandler>();
        services.AddScoped<ICommandHandler<UpdateListingCommand, Result<UpdateListingResponse>>, UpdateListingHandler>();
        services.AddScoped<ICommandHandler<DeleteListingCommand, Result>, DeleteListingHandler>();

        services.AddScoped<ICommandHandler<CreateMemberCommand, Result<CreateMemberResponse>>, CreateMemberHandler>();
        services.AddScoped<IQueryHandler<GetMemberByIdQuery, Result<GetMemberByIdResponse>>, GetMemberByIdHandler>();
        services.AddScoped<IQueryHandler<GetMembersQuery, Result<GetMembersResponse>>, GetMembersHandler>();
        services.AddScoped<ICommandHandler<UpdateMemberCommand, Result<UpdateMemberResponse>>, UpdateMemberHandler>();
        services.AddScoped<ICommandHandler<DeleteMemberCommand, Result>, DeleteMemberHandler>();

        return services;
    }
}
