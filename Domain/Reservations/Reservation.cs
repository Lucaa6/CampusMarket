using CampusMarket.Domain.Listings;

namespace CampusMarket.Domain.Reservations;

public sealed class Reservation
{
    public static readonly TimeSpan DefaultDuration = TimeSpan.FromHours(48);

    public Guid Id { get; private set; }
    public Guid BuyerId { get; private set; }
    public Guid ListingId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public ReservationStatus Status { get; private set; }

    public Reservation(Guid buyerId, Guid listingId, DateTimeOffset createdAt)
    {
        if (buyerId == Guid.Empty)
            throw new ArgumentException("BuyerId cannot be empty.");

        if (listingId == Guid.Empty)
            throw new ArgumentException("ListingId cannot be empty.");

        Id = Guid.NewGuid();
        BuyerId = buyerId;
        ListingId = listingId;
        CreatedAt = createdAt;
        ExpiresAt = createdAt.Add(DefaultDuration);
        Status = ReservationStatus.Active;
    }

    // Used by EF Core when materializing rows.
    private Reservation()
    {
    }

    private Reservation(Reservation other)
    {
        Id = other.Id;
        BuyerId = other.BuyerId;
        ListingId = other.ListingId;
        CreatedAt = other.CreatedAt;
        ExpiresAt = other.ExpiresAt;
        Status = other.Status;
    }

    public Reservation Clone() => new(this);

    public bool IsActive(DateTimeOffset currentTime) =>
        Status == ReservationStatus.Active && currentTime < ExpiresAt;

    public void Cancel(Listing listing, DateTimeOffset currentTime)
    {
        ArgumentNullException.ThrowIfNull(listing);

        if (listing.Id != ListingId)
            throw new ArgumentException("Listing does not match reservation.");

        if (!IsActive(currentTime))
            throw new InvalidOperationException("Cannot cancel an expired or non-active reservation.");

        Status = ReservationStatus.Cancelled;
        listing.ReleaseReservation();
    }

    public void ConfirmSale(Listing listing, DateTimeOffset currentTime)
    {
        ArgumentNullException.ThrowIfNull(listing);

        if (listing.Id != ListingId)
            throw new ArgumentException("Listing does not match reservation.");

        if (!IsActive(currentTime))
            throw new InvalidOperationException("Cannot confirm sale for an expired or non-active reservation.");

        Status = ReservationStatus.Completed;
        listing.ConfirmSale();
    }
}