using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.ConfirmSale;

public sealed class ConfirmSaleHandler : ICommandHandler<ConfirmSaleCommand, Result<ConfirmSaleResponse>>
{
    private readonly IListingRepository _listingRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly TimeProvider _timeProvider;

    public ConfirmSaleHandler(
        IListingRepository listingRepository,
        IReservationRepository reservationRepository,
        TimeProvider timeProvider)
    {
        _listingRepository = listingRepository;
        _reservationRepository = reservationRepository;
        _timeProvider = timeProvider;
    }

    public Result<ConfirmSaleResponse> Handle(ConfirmSaleCommand command)
    {
        var listing = _listingRepository.GetById(command.ListingId);
        if (listing is null)
            return Result<ConfirmSaleResponse>.NotFound("Listing not found.");

        var reservations = _reservationRepository.GetByListingId(listing.Id);
        var activeReservation = reservations.FirstOrDefault(r => r.IsActive(_timeProvider.GetUtcNow()));

        try
        {
            if (activeReservation is not null)
            {
                activeReservation.ConfirmSale(listing, _timeProvider.GetUtcNow());
                _reservationRepository.Update(activeReservation);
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
            _listingRepository.Update(listing);
        }
        catch (ConcurrencyConflictException ex)
        {
            return Result<ConfirmSaleResponse>.Conflict(ex.Message);
        }

        return Result<ConfirmSaleResponse>.Success(ConfirmSaleResponse.From(listing));
    }
}

