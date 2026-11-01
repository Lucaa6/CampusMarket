using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Features.Listings.ReserveListing;

public sealed class ReserveListingHandler : ICommandHandler<ReserveListingCommand, Result<ReserveListingResponse>>
{
    private readonly IListingRepository _listingRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly TimeProvider _timeProvider;

    public ReserveListingHandler(
        IListingRepository listingRepository,
        IMemberRepository memberRepository,
        IReservationRepository reservationRepository,
        TimeProvider timeProvider)
    {
        _listingRepository = listingRepository;
        _memberRepository = memberRepository;
        _reservationRepository = reservationRepository;
        _timeProvider = timeProvider;
    }

    public Result<ReserveListingResponse> Handle(ReserveListingCommand command)
    {
        var listing = _listingRepository.GetById(command.ListingId);
        if (listing is null)
            return Result<ReserveListingResponse>.NotFound("Listing not found.");

        var buyer = _memberRepository.GetById(command.BuyerId);
        if (buyer is null)
            return Result<ReserveListingResponse>.NotFound("Buyer not found.");

        Reservation reservation;
        try
        {
            reservation = buyer.ReserveListing(listing, _timeProvider.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Result<ReserveListingResponse>.Validation(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<ReserveListingResponse>.Conflict(ex.Message);
        }

        try
        {
            _listingRepository.Update(listing);
            _memberRepository.Update(buyer);
            _reservationRepository.Add(reservation);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<ReserveListingResponse>.Conflict("Another buyer reserved this listing concurrently.");
        }

        return Result<ReserveListingResponse>.Success(ReserveListingResponse.From(reservation));
    }
}

