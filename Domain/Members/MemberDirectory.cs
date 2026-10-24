namespace CampusMarket.Domain.Members;

public sealed class MemberDirectory
{
    private readonly IMemberRepository _members;
    private readonly object _gate = new();

    public MemberDirectory(IMemberRepository members)
    {
        _members = members ?? throw new ArgumentNullException(nameof(members));
    }

    public Member Register(string firstName, string lastName, string email)
    {
        var member = new Member(firstName, lastName, email);

        lock (_gate)
        {
            if (IsEmailTaken(member.Email, exceptMemberId: null))
                throw new DuplicateEmailException(member.Email);

            if (!_members.Add(member))
                throw new InvalidOperationException("A member with this Id already exists.");
        }

        return member;
    }

    public Member? ChangeProfile(Guid id, string firstName, string lastName, string email)
    {
        var candidate = new Member(firstName, lastName, email);

        lock (_gate)
        {
            var member = _members.GetById(id);
            if (member is null)
                return null;

            if (IsEmailTaken(candidate.Email, exceptMemberId: id))
                throw new DuplicateEmailException(candidate.Email);

            member.UpdateProfile(firstName, lastName, email);
            _members.Update(member);
            return member;
        }
    }

    private bool IsEmailTaken(string normalizedEmail, Guid? exceptMemberId) =>
        _members.GetAll().Any(m => m.Id != exceptMemberId && m.Email == normalizedEmail);
}
