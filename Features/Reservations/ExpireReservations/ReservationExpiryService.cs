using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;

namespace CampusMarket.Features.Reservations.ExpireReservations;

/// <summary>
/// A reservation expires 48h after creation (see Reservation.IsActive), but nothing flips the listing
/// back to Active by itself. This service does it: lazily before a reserve attempt, and periodically
/// from <see cref="ReservationExpiryWorker"/>.
/// </summary>
public sealed class ReservationExpiryService(
    IListingRepository listings,
    IMemberRepository members,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Releases the listing if it is Reserved but no live reservation backs it. True if released.</summary>
    public bool ReleaseIfExpired(Guid listingId)
    {
        var listing = listings.Get(listingId);
        if (listing is null || listing.Status != ListingStatus.Reserved)
            return false;

        if (members.FindHolderOfActiveReservation(listingId, clock.GetUtcNow()) is not null)
            return false;

        var loadedVersion = listing.Version;
        listing.ReleaseReservation();

        // A conflict means someone else just changed the listing; the next pass will look again.
        return unitOfWork.Commit(new ChangeSet().Update(listing, loadedVersion));
    }

    public int ReleaseAllExpired() =>
        listings.GetAll()
            .Where(l => l.Status == ListingStatus.Reserved)
            .Count(l => ReleaseIfExpired(l.Id));
}

public sealed class ReservationExpiryWorker(
    IServiceScopeFactory scopes,
    TimeProvider clock,
    IConfiguration configuration,
    ILogger<ReservationExpiryWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var seconds = configuration.GetValue("Reservations:SweepIntervalSeconds", 60);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(Math.Max(1, seconds)), clock);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                using var scope = scopes.CreateScope();
                var released = scope.ServiceProvider.GetRequiredService<ReservationExpiryService>().ReleaseAllExpired();
                if (released > 0)
                    logger.LogInformation("Released {Count} listing(s) with expired reservations.", released);
            }
        }
        catch (OperationCanceledException)
        {
            // normal shutdown
        }
    }
}
