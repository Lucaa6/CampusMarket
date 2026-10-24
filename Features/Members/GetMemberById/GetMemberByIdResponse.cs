using CampusMarket.Domain.Members;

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
