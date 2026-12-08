using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Reservations.CancelReservation;

public sealed class CancelReservationHandler(
    IReservationRepository reservationRepository,
    IListingRepository listingRepository,
    TimeProvider timeProvider) : ICommandHandler<CancelReservationCommand, Result<CancelReservationResponse>>
{
    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Result<CancelReservationResponse>> HandleAsync(CancelReservationCommand command, CancellationToken cancellationToken)
    {
        var reservation = await _reservationRepository.GetByIdAsync(command.Id, cancellationToken);
        if (reservation is null)
            return Result<CancelReservationResponse>.NotFound("Reservation not found.");

        // Doar cumpărătorul care a făcut rezervarea o poate anula.
        if (reservation.BuyerId != command.CurrentUserId)
            return Result<CancelReservationResponse>.Forbidden("Only the buyer who made this reservation can cancel it.");

        var listing = await _listingRepository.GetByIdAsync(reservation.ListingId, cancellationToken);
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

        await _reservationRepository.UpdateAsync(reservation, cancellationToken);
        await _listingRepository.UpdateAsync(listing, cancellationToken);

        return Result<CancelReservationResponse>.Success(CancelReservationResponse.From(reservation));
    }
}
