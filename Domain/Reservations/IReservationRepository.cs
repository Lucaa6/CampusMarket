namespace CampusMarket.Domain.Reservations;

public interface IReservationRepository
{
    Task<bool> AddAsync(Reservation reservation, CancellationToken cancellationToken = default);

    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reservation>> GetByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reservation>> GetByListingIdAsync(Guid listingId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reservation>> GetByStatusAsync(ReservationStatus status, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
