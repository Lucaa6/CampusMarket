using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Members.DeleteMember;
using CampusMarket.Features.Members.GetMemberById;
using CampusMarket.Features.Members.GetMembers;
using CampusMarket.Features.Members.GetMyReservations;
using CampusMarket.Features.Members.UpdateMember;

namespace CampusMarket.Features.Members;

public static class MembersEndpoints
{
    public static IEndpointRouteBuilder MapMembersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/members").WithTags("Members");

        CreateMemberEndpoint.Map(group);
        GetMemberByIdEndpoint.Map(group);
        GetMembersEndpoint.Map(group);
        UpdateMemberEndpoint.Map(group);
        DeleteMemberEndpoint.Map(group);
        GetMyReservationsEndpoint.Map(group);

        return app;
    }
}
