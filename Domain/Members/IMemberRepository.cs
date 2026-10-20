namespace CampusMarket.Domain.Members;

public interface IMemberRepository
{
    bool Add(Member member);
    Member? GetById(Guid id);
    IReadOnlyList<Member> GetAll();
    bool Update(Member member);
    bool Delete(Guid id);   
}