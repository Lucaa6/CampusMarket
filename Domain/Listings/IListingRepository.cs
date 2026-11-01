namespace CampusMarket.Domain.Listings;

public interface IListingRepository
{
    bool Add(Listing listing);
    Listing? GetById(Guid id);
    IReadOnlyList<Listing> GetAll(
        string? category = null, 
        ListingStatus? status = null, 
        string? searchTerm = null,
        ListingCondition? condition = null,
        int pageNumber = 1, 
        int pageSize = 10);
    bool Update(Listing listing);   
    bool Delete(Guid id);
}