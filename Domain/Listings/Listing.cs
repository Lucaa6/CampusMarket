using CampusMarket.Domain.Members;

namespace CampusMarket.Domain.Listings;

public sealed class Listing
{
    private readonly List<FavoriteListing> _favoritedBy = new();

    public Guid Id { get; private set; }
    public Guid SellerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public ListingCondition Condition { get; private set; }
    public int AgeInMonths { get; private set; }
    public Money AskingPrice { get; private set; } = null!;
    public ListingStatus Status { get; private set; }
    public int Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public string? ImageUrl { get; private set; }

    public IReadOnlyList<FavoriteListing> FavoritedBy => _favoritedBy.AsReadOnly();
    private Listing() { }
    public Listing(
        Guid sellerId,
        string title,
        string category,
        ListingCondition condition,
        int ageInMonths,
        Money askingPrice,
        DateTimeOffset? createdAt = null,
        string? imageUrl = null)
    {
        if (sellerId == Guid.Empty)
            throw new ArgumentException("SellerId cannot be empty.");

        ValidateDetails(title, category, condition, ageInMonths, askingPrice);

        Id = Guid.NewGuid();
        SellerId = sellerId;
        Title = title.Trim();
        Category = category.Trim();
        Condition = condition;
        AgeInMonths = ageInMonths;
        AskingPrice = askingPrice;
        Status = ListingStatus.Draft;
        Version = 1;
        CreatedAt = createdAt ?? DateTimeOffset.UtcNow;
        ImageUrl = string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl.Trim();
    }

    public void UpdateDetails(
        string title,
        string category,
        ListingCondition condition,
        int ageInMonths,
        Money askingPrice)
    {
        if (Status == ListingStatus.Sold)
            throw new InvalidOperationException("Cannot update a sold listing.");

        ValidateDetails(title, category, condition, ageInMonths, askingPrice);

        Title = title.Trim();
        Category = category.Trim();
        Condition = condition;
        AgeInMonths = ageInMonths;
        AskingPrice = askingPrice;
        Version++;
    }

    public void Publish()
    {
        if (Status != ListingStatus.Draft)
            throw new InvalidOperationException("Only draft listings can be published.");

        Status = ListingStatus.Active;
        Version++;
    }

    public void MarkAsReserved(Guid buyerId)
    {
        if (SellerId == buyerId)
            throw new InvalidOperationException("A seller cannot reserve their own listing.");

        if (Status == ListingStatus.Sold)
            throw new InvalidOperationException("A sold listing cannot be reserved.");

        if (Status != ListingStatus.Active)
            throw new InvalidOperationException("Only active listings can be reserved.");

        Status = ListingStatus.Reserved;
        Version++;
    }

    public void ReleaseReservation()
    {
        if (Status != ListingStatus.Reserved)
            throw new InvalidOperationException("Listing is not currently reserved.");

        Status = ListingStatus.Active;
        Version++;
    }

    public void ConfirmSale()
    {
        if (Status != ListingStatus.Reserved)
            throw new InvalidOperationException("Only reserved listings can be marked as sold.");

        Status = ListingStatus.Sold;
        Version++;
    }

    internal void AddFavoriteLink(FavoriteListing favorite)
    {
        if (_favoritedBy.All(f => f.MemberId != favorite.MemberId))
            _favoritedBy.Add(favorite);
    }

    internal void RemoveFavoriteLink(Guid memberId)
    {
        _favoritedBy.RemoveAll(f => f.MemberId == memberId);
    }

    private static void ValidateDetails(string title, string category, ListingCondition condition, int ageInMonths, Money askingPrice)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be empty.");

        if (!Enum.IsDefined(condition))
            throw new ArgumentException("Condition is not valid.");

        if (ageInMonths < 0)
            throw new ArgumentException("Product age cannot be negative.");

        ArgumentNullException.ThrowIfNull(askingPrice);
    }
}