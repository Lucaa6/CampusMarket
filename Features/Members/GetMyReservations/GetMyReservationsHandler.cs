using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMyReservations;

public sealed class GetMyReservationsHandler(
    IMemberRepository memberRepository,
    IReservationRepository reservationRepository) : IQueryHandler<GetMyReservationsQuery, Result<GetMyReservationsResponse>>
{
    private readonly IMemberRepository _memberRepository = memberRepository;
    private readonly IReservationRepository _reservationRepository = reservationRepository;

    public async Task<Result<GetMyReservationsResponse>> HandleAsync(GetMyReservationsQuery query, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(query.MemberId, cancellationToken);
        if (member is null)
            return Result<GetMyReservationsResponse>.NotFound("Member not found.");

        var reservations = await _reservationRepository.GetByBuyerIdAsync(query.MemberId, cancellationToken);
        var items = reservations.Select(ReservationItem.From).ToList();

        return Result<GetMyReservationsResponse>.Success(new GetMyReservationsResponse(items.Count, items));
    }
}
