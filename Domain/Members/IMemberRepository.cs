namespace CampusMarket.Domain.Members;

public interface IMemberRepository
{
    /// <summary>Returns false when the id or the email is already taken.</summary>
    bool Add(Member member);
    Member? GetById(Guid id);
    IReadOnlyList<Member> GetAll();
    bool Update(Member member);
    bool Delete(Guid id);

    /// <summary>The member whose reservations contain the given reservation.</summary>
    Member? GetByReservationId(Guid reservationId);

    /// <summary>The buyer holding a non-expired active reservation on the listing, if any.</summary>
    Member? FindHolderOfActiveReservation(Guid listingId, DateTimeOffset currentTime);
}
