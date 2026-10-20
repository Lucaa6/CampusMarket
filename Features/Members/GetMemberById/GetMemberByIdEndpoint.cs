using CampusMarket.Domain.Members;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusMarket.Features.Members.GetMemberById;

public sealed record GetMemberByIdResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateTimeOffset RegisteredAt,
    int ReservationsCount,
    int FavoritesCount)
{
    public static GetMemberByIdResponse From(Member m) => new(
        m.Id, m.FirstName, m.LastName, m.Email, m.RegisteredAt,
        m.Reservations.Count, m.FavoriteListings.Count);
}

public static class GetMemberByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", Handle).WithName("GetMemberById");

    private static Results<Ok<GetMemberByIdResponse>, NotFound> Handle(
        Guid id,
        IMemberRepository repository)
    {
        var member = repository.GetById(id);

        return member is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(GetMemberByIdResponse.From(member));
    }
}
