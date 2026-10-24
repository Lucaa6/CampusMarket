using CampusMarket.Domain.Listings;

namespace CampusMarket.Tests.Builders;

public static class ListingBuilder
{
    public static Listing Draft(
        Guid? sellerId = null,
        string title = "Calculus textbook",
        string category = "Books",
        DateTimeOffset? createdAt = null) =>
        new(
            sellerId ?? Guid.NewGuid(),
            title,
            category,
            ListingCondition.Good,
            12,
            new Money(50m),
            createdAt);

    public static Listing Active(Guid? sellerId = null, string category = "Books", DateTimeOffset? createdAt = null)
    {
        var listing = Draft(sellerId, category: category, createdAt: createdAt);
        listing.Publish();
        return listing;
    }

    public static Listing Reserved(Guid? sellerId = null, string category = "Books", DateTimeOffset? createdAt = null)
    {
        var listing = Active(sellerId, category, createdAt);
        listing.MarkAsReserved(Guid.NewGuid());
        return listing;
    }

    public static Listing Sold(Guid? sellerId = null, string category = "Books", DateTimeOffset? createdAt = null)
    {
        var listing = Reserved(sellerId, category, createdAt);
        listing.ConfirmSale();
        return listing;
    }

    public static Listing WithStatus(ListingStatus status, Guid? sellerId = null, string category = "Books", DateTimeOffset? createdAt = null) =>
        status switch
        {
            ListingStatus.Draft => Draft(sellerId, category: category, createdAt: createdAt),
            ListingStatus.Active => Active(sellerId, category, createdAt),
            ListingStatus.Reserved => Reserved(sellerId, category, createdAt),
            _ => Sold(sellerId, category, createdAt)
        };
}
