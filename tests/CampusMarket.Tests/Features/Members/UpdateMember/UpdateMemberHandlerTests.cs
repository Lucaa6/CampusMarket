using CampusMarket.Domain.Members;
using CampusMarket.Features.Members.UpdateMember;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.UpdateMember;

public sealed class UpdateMemberHandlerTests
{
    private readonly FakeMemberRepository _repository = new();
    private readonly UpdateMemberHandler _handler;

    public UpdateMemberHandlerTests()
    {
        _handler = new UpdateMemberHandler(new MemberDirectory(_repository));
    }

    [Fact]
    public async Task ExistingMember_ReturnsUpdatedProfile()
    {
        var member = new Member("Ana", "Pop", "ana.pop@campus.ro");
        await _repository.AddAsync(member);

        var result = await _handler.HandleAsync(
            new UpdateMemberCommand(member.Id, "Maria", "Ionescu", "Maria@Campus.ro"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new
        {
            member.Id,
            FirstName = "Maria",
            LastName = "Ionescu",
            Email = "maria@campus.ro"
        });
    }

    [Fact]
    public async Task UnknownMember_ReturnsNotFound()
    {
        var result = await _handler.HandleAsync(
            new UpdateMemberCommand(Guid.NewGuid(), "Maria", "Ionescu", "maria@campus.ro"),
            CancellationToken.None);

        result.Error.Should().Be(Error.NotFound("Member not found."));
    }

    [Fact]
    public async Task InvalidEmail_ReturnsValidationError()
    {
        var member = new Member("Ana", "Pop", "ana.pop@campus.ro");
        await _repository.AddAsync(member);

        var result = await _handler.HandleAsync(
            new UpdateMemberCommand(member.Id, "Maria", "Ionescu", "invalid"),
            CancellationToken.None);

        result.Error.Should().Be(Error.Validation("A valid email is required."));
    }

    [Fact]
    public async Task EmailUsedByAnotherMember_ReturnsConflict()
    {
        await _repository.AddAsync(new Member("Ana", "Pop", "ana@campus.ro"));
        var member = new Member("Maria", "Ionescu", "maria@campus.ro");
        await _repository.AddAsync(member);

        var result = await _handler.HandleAsync(
            new UpdateMemberCommand(member.Id, "Maria", "Ionescu", "ANA@campus.ro"),
            CancellationToken.None);

        result.Error.Should().Be(Error.Conflict("A member with email 'ana@campus.ro' already exists."));
    }

    [Fact]
    public async Task ValidNewPassword_UpdatesPasswordHash()
    {
        var member = new Member("Ana", "Pop", "ana.pop@campus.ro", "old-hash");
        await _repository.AddAsync(member);

        var result = await _handler.HandleAsync(
            new UpdateMemberCommand(member.Id, "Ana", "Pop", "ana.pop@campus.ro", "NewSecret123!"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        BCrypt.Net.BCrypt.Verify("NewSecret123!", member.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task ShortNewPassword_ReturnsValidationError()
    {
        var member = new Member("Ana", "Pop", "ana.pop@campus.ro", "old-hash");
        await _repository.AddAsync(member);

        var result = await _handler.HandleAsync(
            new UpdateMemberCommand(member.Id, "Ana", "Pop", "ana.pop@campus.ro", "123"),
            CancellationToken.None);

        result.Error.Should().Be(Error.Validation("Password must be at least 6 characters long."));
    }
}
