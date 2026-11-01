namespace CampusMarket.Domain.Reservations;

public interface IReservationRepository
{
    bool Add(Reservation reservation);
    Reservation? GetById(Guid id);
    IReadOnlyList<Reservation> GetByBuyerId(Guid buyerId);
    IReadOnlyList<Reservation> GetByListingId(Guid listingId);
    bool Update(Reservation reservation);
    bool Delete(Guid id);
}

