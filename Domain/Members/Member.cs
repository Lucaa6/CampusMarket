using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Reservations;

namespace CampusMarket.Domain.Members;

public sealed class Member
{
    public const int MaxActiveReservations = 3;
    private Member() { }
    private readonly List<Reservation> _reservations = new();
    private readonly List<FavoriteListing> _favoriteListings = new();

    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset RegisteredAt { get; private set; }

    public IReadOnlyList<Reservation> Reservations => _reservations.AsReadOnly();
    public IReadOnlyList<FavoriteListing> FavoriteListings => _favoriteListings.AsReadOnly();

    public Member(string firstName, string lastName, string email,string? passwordHash = null, DateTimeOffset? registeredAt = null)
    {
        ValidateProfile(firstName, lastName, email);

        Id = Guid.NewGuid();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash ?? string.Empty;
        RegisteredAt = registeredAt ?? DateTimeOffset.UtcNow;
    }

    public void UpdateProfile(string firstName, string lastName, string email)
    {
        ValidateProfile(firstName, lastName, email);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
    }

    public void UpdatePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty.");

        PasswordHash = passwordHash;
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
        return reservation;
    }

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