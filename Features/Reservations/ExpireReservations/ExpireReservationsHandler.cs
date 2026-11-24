using CampusMarket.Domain.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Reservations.ExpireReservations;

/// <summary>
/// Closes every reservation whose 48h window has passed and gives its listing back to the market.
/// Runs on a schedule from <c>ReservationExpiryWorker</c>, but is an ordinary command so it can also
/// be triggered on demand or in tests.
/// </summary>
public sealed class ExpireReservationsHandler
    : ICommandHandler<ExpireReservationsCommand, Result<ExpireReservationsResponse>>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IListingRepository _listingRepository;
    private readonly TimeProvider _timeProvider;

    public ExpireReservationsHandler(
        IReservationRepository reservationRepository,
        IListingRepository listingRepository,
        TimeProvider timeProvider)
    {
        _reservationRepository = reservationRepository;
        _listingRepository = listingRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<ExpireReservationsResponse>> HandleAsync(ExpireReservationsCommand command, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();

        // Only Active reservations can be overdue; everything else is already closed.
        var active = await _reservationRepository.GetByStatusAsync(ReservationStatus.Active, cancellationToken);
        var overdue = active.Where(r => r.IsOverdue(now));

        var expiredCount = 0;

        // One listing can hold at most one Active reservation (partial unique index), but grouping
        // keeps the loop correct even if that ever changes and loads each listing only once.
        foreach (var group in overdue.GroupBy(r => r.ListingId))
        {
            var listing = await _listingRepository.GetByIdAsync(group.Key, cancellationToken);
            if (listing is null)
                continue;

            var reservations = group.ToList();

            try
            {
                var released = ReservationExpiry.ExpireOverdue(listing, reservations, now);
                if (released == 0)
                    continue;

                // Persist the listing release first, then each closed reservation.
                await _listingRepository.UpdateAsync(listing, cancellationToken);
                foreach (var reservation in reservations)
                    await _reservationRepository.UpdateAsync(reservation, cancellationToken);

                expiredCount += released;
            }
            catch (ConcurrencyConflictException)
            {
                // A buyer cancelled or the seller confirmed the sale between our read and write;
                // that listing is already settled, so skip it and let the next sweep catch the rest.
            }
        }

        return Result<ExpireReservationsResponse>.Success(new ExpireReservationsResponse(expiredCount));
    }
}
