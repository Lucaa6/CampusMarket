using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Domain.Members;

public sealed class Member
{
    public const int MaxActiveReservations = 3;

    private readonly List<Reservation> _reservations = new();
    private readonly List<FavoriteListing> _favoriteListings = new();

    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public DateTimeOffset RegisteredAt { get; private set; }
    public int Version { get; private set; }

    public IReadOnlyList<Reservation> Reservations => _reservations.AsReadOnly();
    public IReadOnlyList<FavoriteListing> FavoriteListings => _favoriteListings.AsReadOnly();

    public Member(string firstName, string lastName, string email, DateTimeOffset? registeredAt = null)
    {
        ValidateProfile(firstName, lastName, email);

        Id = Guid.NewGuid();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        RegisteredAt = registeredAt ?? DateTimeOffset.UtcNow;
        Version = 1;
    }

    // Used by EF Core when materializing rows.
    private Member()
    {
        FirstName = null!;
        LastName = null!;
        Email = null!;
    }

    private Member(Member other)
    {
        Id = other.Id;
        FirstName = other.FirstName;
        LastName = other.LastName;
        Email = other.Email;
        RegisteredAt = other.RegisteredAt;
        Version = other.Version;
        _reservations.AddRange(other._reservations.Select(r => r.Clone()));
        _favoriteListings.AddRange(other._favoriteListings);
    }

    /// <summary>Independent copy used by the repositories so that a stored instance is never mutated in place.</summary>
    public Member Clone() => new(this);

    public void UpdateProfile(string firstName, string lastName, string email)
    {
        ValidateProfile(firstName, lastName, email);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
    }

    public Reservation ReserveListing(Listing listing, DateTimeOffset currentTime)
    {
        ArgumentNullException.ThrowIfNull(listing);

        var activeCount = _reservations.Count(r => r.IsActive(currentTime));
        if (activeCount >= MaxActiveReservations)
            throw new InvalidOperationException($"A buyer can hold at most {MaxActiveReservations} active reservations.");

        listing.MarkAsReserved(Id);

        var reservation = new Reservation(Id, listing.Id, currentTime);
        _reservations.Add(reservation);
        Version++;
        return reservation;
    }

    public Reservation CancelReservation(Guid reservationId, Listing listing, DateTimeOffset currentTime)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId)
            ?? throw new InvalidOperationException("Reservation not found for this member.");

        reservation.Cancel(listing, currentTime);
        Version++;
        return reservation;
    }

    /// <summary>Called on the buyer who holds the reservation, when the seller confirms the sale.</summary>
    public Reservation ConfirmSaleOf(Listing listing, DateTimeOffset currentTime)
    {
        ArgumentNullException.ThrowIfNull(listing);

        var reservation = _reservations.FirstOrDefault(r => r.ListingId == listing.Id && r.IsActive(currentTime))
            ?? throw new InvalidOperationException("No active reservation for this listing.");

        reservation.ConfirmSale(listing, currentTime);
        Version++;
        return reservation;
    }

    public Reservation? FindActiveReservationFor(Guid listingId, DateTimeOffset currentTime) =>
        _reservations.FirstOrDefault(r => r.ListingId == listingId && r.IsActive(currentTime));

    public void AddFavorite(Listing listing, DateTimeOffset? addedAt = null)
    {
        ArgumentNullException.ThrowIfNull(listing);

        if (_favoriteListings.Any(f => f.ListingId == listing.Id))
            throw new InvalidOperationException("Listing is already in favorites.");

        var favorite = new FavoriteListing(Id, listing.Id, addedAt);
        _favoriteListings.Add(favorite);
        listing.AddFavoriteLink(favorite);
    }

    public void RemoveFavorite(Listing listing)
    {
        ArgumentNullException.ThrowIfNull(listing);

        var removed = _favoriteListings.RemoveAll(f => f.ListingId == listing.Id);
        if (removed == 0)
            throw new InvalidOperationException("Listing was not found in favorites.");

        listing.RemoveFavoriteLink(Id);
    }

    private static void ValidateProfile(string firstName, string lastName, string email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("A valid email is required.");
    }
}