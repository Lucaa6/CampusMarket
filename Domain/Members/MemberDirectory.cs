namespace CampusMarket.Domain.Members;

// Classic constructor on purpose: it validates the dependency and defaults the clock,
// which is initialization logic rather than plain dependency capture.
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
    public async Task<Member> RegisterAsync(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        var member = new Member(firstName, lastName, email, passwordHash, _clock.GetUtcNow());

        if (await IsEmailTakenAsync(member.Email, exceptMemberId: null, cancellationToken))
            throw new DuplicateEmailException(member.Email);

        if (!await _members.AddAsync(member, cancellationToken))
            throw new MemberAlreadyExistsException();

        return member;
    }

    public async Task<Member?> ChangeProfileAsync(
        Guid id,
        string firstName,
        string lastName,
        string email,
        string? passwordHash = null,
        CancellationToken cancellationToken = default)
    {
        var candidate = new Member(firstName, lastName, email);

        var member = await _members.GetByIdAsync(id, cancellationToken);
        if (member is null)
            return null;

        if (await IsEmailTakenAsync(candidate.Email, exceptMemberId: id, cancellationToken))
            throw new DuplicateEmailException(candidate.Email);

        member.UpdateProfile(firstName, lastName, email);
        if (!string.IsNullOrWhiteSpace(passwordHash))
            member.UpdatePassword(passwordHash);

        await _members.UpdateAsync(member, cancellationToken);
        return member;
    }

    private async Task<bool> IsEmailTakenAsync(string normalizedEmail, Guid? exceptMemberId, CancellationToken cancellationToken) =>
        (await _members.GetAllAsync(cancellationToken)).Any(m => m.Id != exceptMemberId && m.Email == normalizedEmail);
}
