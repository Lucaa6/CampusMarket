using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Members.DeleteMember;
using CampusMarket.Features.Members.GetMemberById;
using CampusMarket.Features.Members.GetMembers;
using CampusMarket.Features.Members.GetMyFavorites;
using CampusMarket.Features.Members.GetMyReservations;
using CampusMarket.Features.Members.Login;
using CampusMarket.Features.Members.UpdateMember;

namespace CampusMarket.Features.Members;

public static class MembersRouter
{
    public static IEndpointRouteBuilder MapMembersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/members").WithTags("Members");

        CreateMemberEndpoint.Map(group);
        MemberByIdEndpoint.Map(group);
        MembersEndpoint.Map(group);
        UpdateMemberEndpoint.Map(group);
        DeleteMemberEndpoint.Map(group);
        MyReservationsEndpoint.Map(group);
        MyFavoritesEndpoint.Map(group);
        LoginEndpoint.Map(group);

        return app;
    }
}
