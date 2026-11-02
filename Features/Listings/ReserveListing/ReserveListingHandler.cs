using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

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

        var now = _timeProvider.GetUtcNow();

        try
        {
            ReleaseOverdueReservations(listing, now);

            Reservation reservation;
            try
            {
                reservation = buyer.ReserveListing(listing, now);
            }
            catch (ArgumentException ex)
            {
                return Result<ReserveListingResponse>.Validation(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Result<ReserveListingResponse>.Conflict(ex.Message);
            }

            // Version is a concurrency token on Listing and the database allows a single active
            // reservation per listing: the loser of a race gets ConcurrencyConflictException -> 409.
            _listingRepository.Update(listing);
            _memberRepository.Update(buyer);
            _reservationRepository.Add(reservation);

            return Result<ReserveListingResponse>.Success(ReserveListingResponse.From(reservation));
        }
        catch (ConcurrencyConflictException)
        {
            return Result<ReserveListingResponse>.Conflict("Another buyer reserved this listing concurrently.");
        }
    }

    // A reservation whose 48h window passed must not keep the listing blocked until a background job runs.
    private void ReleaseOverdueReservations(Listing listing, DateTimeOffset now)
    {
        if (listing.Status != ListingStatus.Reserved)
            return;

        var released = ReservationExpiry.ExpireOverdue(
            listing, _reservationRepository.GetByListingId(listing.Id), now);

        // Persisted on its own, before the new reservation is inserted.
        if (released > 0)
            _listingRepository.Update(listing);
    }
}
