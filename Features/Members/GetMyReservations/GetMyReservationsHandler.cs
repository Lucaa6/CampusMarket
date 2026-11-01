using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMyReservations;

public sealed class GetMyReservationsHandler : IQueryHandler<GetMyReservationsQuery, Result<GetMyReservationsResponse>>
{
    private readonly IMemberRepository _memberRepository;
    private readonly IReservationRepository _reservationRepository;

    public GetMyReservationsHandler(
        IMemberRepository memberRepository,
        IReservationRepository reservationRepository)
    {
        _memberRepository = memberRepository;
        _reservationRepository = reservationRepository;
    }

    public Result<GetMyReservationsResponse> Handle(GetMyReservationsQuery query)
    {
        var member = _memberRepository.GetById(query.MemberId);
        if (member is null)
            return Result<GetMyReservationsResponse>.NotFound("Member not found.");

        var reservations = _reservationRepository.GetByBuyerId(query.MemberId);
        var items = reservations.Select(ReservationItem.From).ToList();

        return Result<GetMyReservationsResponse>.Success(new GetMyReservationsResponse(items.Count, items));
    }
}

