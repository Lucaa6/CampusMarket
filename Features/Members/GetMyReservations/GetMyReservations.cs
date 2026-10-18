using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Features.Members.GetMyReservations;

public sealed record GetMyReservationsQuery(Guid MemberId);

/// <summary>Status is Active, Cancelled, Completed or Expired (an Active reservation past its 48h).</summary>
public sealed record MyReservationDto(
    Guid ReservationId,
    Guid ListingId,
    string? ListingTitle,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    string Status);

public sealed class GetMyReservationsHandler(IMemberRepository members, IListingRepository listings, TimeProvider clock)
    : IHandler<GetMyReservationsQuery, IReadOnlyList<MyReservationDto>>
{
    public Result<IReadOnlyList<MyReservationDto>> Handle(GetMyReservationsQuery query)
    {
        var member = members.GetById(query.MemberId);
        if (member is null)
            return Error.NotFound("member.not_found", "Member not found.");

        var now = clock.GetUtcNow();

        IReadOnlyList<MyReservationDto> result = member.Reservations
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new MyReservationDto(
                r.Id,
                r.ListingId,
                listings.Get(r.ListingId)?.Title,
                r.CreatedAt,
                r.ExpiresAt,
                r.Status == ReservationStatus.Active && !r.IsActive(now) ? "Expired" : r.Status.ToString()))
            .ToList();

        return Result<IReadOnlyList<MyReservationDto>>.Success(result);
    }
}

public static class GetMyReservationsEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/api/members/{id:guid}/reservations",
            (Guid id, IHandler<GetMyReservationsQuery, IReadOnlyList<MyReservationDto>> handler) =>
                handler.Handle(new GetMyReservationsQuery(id)).ToHttp());
}
