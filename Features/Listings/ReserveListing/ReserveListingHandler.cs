using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Listings.ReserveListing;

public sealed class ReserveListingHandler(
    IListingRepository listingRepository,
    IMemberRepository memberRepository,
    IReservationRepository reservationRepository,
    TimeProvider timeProvider) : ICommandHandler<ReserveListingCommand, Result<ReserveListingResponse>>
{
    private readonly IListingRepository _listingRepository = listingRepository;
    private readonly IMemberRepository _memberRepository = memberRepository;
    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<Result<ReserveListingResponse>> HandleAsync(ReserveListingCommand command, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(command.ListingId, cancellationToken);
        if (listing is null)
            return Result<ReserveListingResponse>.NotFound("Listing not found.");

        var buyer = await _memberRepository.GetByIdAsync(command.BuyerId, cancellationToken);
        if (buyer is null)
            return Result<ReserveListingResponse>.NotFound("Buyer not found.");

        var now = _timeProvider.GetUtcNow();

        try
        {
            await ReleaseOverdueReservationsAsync(listing, now, cancellationToken);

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
            await _listingRepository.UpdateAsync(listing, cancellationToken);
            await _memberRepository.UpdateAsync(buyer, cancellationToken);
            await _reservationRepository.AddAsync(reservation, cancellationToken);

            return Result<ReserveListingResponse>.Success(ReserveListingResponse.From(reservation));
        }
        catch (ConcurrencyConflictException)
        {
            return Result<ReserveListingResponse>.Conflict("Another buyer reserved this listing concurrently.");
        }
    }

    // A reservation whose 48h window passed must not keep the listing blocked until a background job runs.
    private async Task ReleaseOverdueReservationsAsync(Listing listing, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (listing.Status != ListingStatus.Reserved)
            return;

        var released = ReservationExpiry.ExpireOverdue(
            listing, await _reservationRepository.GetByListingIdAsync(listing.Id, cancellationToken), now);

        // Persisted on its own, before the new reservation is inserted.
        if (released > 0)
            await _listingRepository.UpdateAsync(listing, cancellationToken);
    }
}
