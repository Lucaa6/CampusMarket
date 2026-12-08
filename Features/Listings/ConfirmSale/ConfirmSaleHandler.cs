using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.ConfirmSale;

public sealed class ConfirmSaleHandler(
    IListingRepository listingRepository,
    IReservationRepository reservationRepository,
    TimeProvider timeProvider) : ICommandHandler<ConfirmSaleCommand, Result<ConfirmSaleResponse>>
{
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Result<ConfirmSaleResponse>> HandleAsync(ConfirmSaleCommand command, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(command.ListingId, cancellationToken);
        if (listing is null)
            return Result<ConfirmSaleResponse>.NotFound("Listing not found.");

        // Doar vânzătorul anunțului poate confirma vânzarea (regula din README).
        if (listing.SellerId != command.CurrentUserId)
            return Result<ConfirmSaleResponse>.Forbidden("Only the seller can confirm the sale of this listing.");

        var reservations = await _reservationRepository.GetByListingIdAsync(listing.Id, cancellationToken);
        var activeReservation = reservations.FirstOrDefault(r => r.IsActive(_timeProvider.GetUtcNow()));

        try
        {
            if (activeReservation is not null)
            {
                activeReservation.ConfirmSale(listing, _timeProvider.GetUtcNow());
                await _reservationRepository.UpdateAsync(activeReservation, cancellationToken);
            }
            else
            {
                listing.ConfirmSale();
            }
        }
        catch (InvalidOperationException ex)
        {
            return Result<ConfirmSaleResponse>.Conflict(ex.Message);
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<ConfirmSaleResponse>.Conflict(ex.Message);
        }

        try
        {
            await _listingRepository.UpdateAsync(listing, cancellationToken);
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<ConfirmSaleResponse>.Conflict(ex.Message);
        }

        return Result<ConfirmSaleResponse>.Success(ConfirmSaleResponse.From(listing));
    }
}
