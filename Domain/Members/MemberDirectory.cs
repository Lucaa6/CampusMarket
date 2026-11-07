namespace CampusMarket.Domain.Members;

public sealed class MemberDirectory
{
    private readonly IMemberRepository _members;
    private readonly TimeProvider _clock;

    public MemberDirectory(IMemberRepository members, TimeProvider? clock = null)
    {
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _clock = clock ?? TimeProvider.System;
    }

    // The e-mail pre-check gives a friendly error in the common case. It cannot be the only guard
    // (two requests can pass it together), so the database has a unique index on Email and the
    // repository turns that violation into DuplicateEmailException as well.
    public Member Register(string firstName, string lastName, string email , string passwordHash)
    {
        var member = new Member(firstName, lastName, email, passwordHash,_clock.GetUtcNow());

        if (IsEmailTaken(member.Email, exceptMemberId: null))
            throw new DuplicateEmailException(member.Email);

        if (!_members.Add(member))
            throw new InvalidOperationException("A member with this Id already exists.");
       
        return member;
    }

    public Member? ChangeProfile(Guid id, string firstName, string lastName, string email)
    {
        var candidate = new Member(firstName, lastName, email);

        var member = _members.GetById(id);
        if (member is null)
            return null;

        if (IsEmailTaken(candidate.Email, exceptMemberId: id))
            throw new DuplicateEmailException(candidate.Email);

        member.UpdateProfile(firstName, lastName, email);
        _members.Update(member);
        return member;
    }

    private bool IsEmailTaken(string normalizedEmail, Guid? exceptMemberId) =>
        _members.GetAll().Any(m => m.Id != exceptMemberId && m.Email == normalizedEmail);
}
