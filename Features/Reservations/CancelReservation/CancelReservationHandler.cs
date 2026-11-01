using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Reservations.CancelReservation;

public sealed class CancelReservationHandler : ICommandHandler<CancelReservationCommand, Result<CancelReservationResponse>>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IListingRepository _listingRepository;
    private readonly TimeProvider _timeProvider;

    public CancelReservationHandler(
        IReservationRepository reservationRepository,
        IListingRepository listingRepository,
        TimeProvider timeProvider)
    {
        _reservationRepository = reservationRepository;
        _listingRepository = listingRepository;
        _timeProvider = timeProvider;
    }

    public Result<CancelReservationResponse> Handle(CancelReservationCommand command)
    {
        var reservation = _reservationRepository.GetById(command.Id);
        if (reservation is null)
            return Result<CancelReservationResponse>.NotFound("Reservation not found.");

        var listing = _listingRepository.GetById(reservation.ListingId);
        if (listing is null)
            return Result<CancelReservationResponse>.NotFound("Listing not found.");

        try
        {
            reservation.Cancel(listing, _timeProvider.GetUtcNow());
        }
        catch (ArgumentException ex)
        {
            return Result<CancelReservationResponse>.Validation(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<CancelReservationResponse>.Conflict(ex.Message);
        }

        _reservationRepository.Update(reservation);
        _listingRepository.Update(listing);

        return Result<CancelReservationResponse>.Success(CancelReservationResponse.From(reservation));
    }
}

