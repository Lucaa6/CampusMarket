namespace CampusMarket.Domain.Listings;

public interface IListingRepository
{
    bool Add(Listing listing);
    Listing? GetById(Guid id);
    IReadOnlyList<Listing> GetAll();
    bool Update(Listing listing);   
    bool Delete(Guid id);
}