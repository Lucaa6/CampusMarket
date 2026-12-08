namespace CampusMarket.Domain.Members;

public sealed class FavoriteListing
{
    private FavoriteListing() { }
    public Guid MemberId { get; private set; }
    public Guid ListingId { get; private set; }
    public DateTimeOffset AddedAt { get; private set; }

    public FavoriteListing(Guid memberId, Guid listingId, DateTimeOffset? addedAt = null)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("MemberId cannot be empty.");

        if (listingId == Guid.Empty)
            throw new ArgumentException("ListingId cannot be empty.");

        MemberId = memberId;
        ListingId = listingId;
        AddedAt = addedAt ?? DateTimeOffset.UtcNow;
    }
}