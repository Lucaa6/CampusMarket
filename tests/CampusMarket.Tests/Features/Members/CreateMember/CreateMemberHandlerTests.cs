using CampusMarket.Domain.Members;
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.CreateMember;

public sealed class CreateMemberHandlerTests
{
    private readonly FakeMemberRepository _repository = new();
    private readonly CreateMemberHandler _handler;

    public CreateMemberHandlerTests()
    {
        _handler = new CreateMemberHandler(new MemberDirectory(_repository));
    }

    [Fact]
    public async Task ValidCommand_ReturnsNormalizedMemberAndStoresIt()
    {
        var result = await _handler.HandleAsync(
            new CreateMemberCommand(" Ana ", " Pop ", "Ana@Campus.ro", "StrongPassword1!"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new
        {
            FirstName = "Ana",
            LastName = "Pop",
            Email = "ana@campus.ro"
        });
        (await _repository.GetByIdAsync(result.Value!.Id)).Should().NotBeNull();
    }

    [Fact]
    public async Task InvalidEmail_ReturnsValidationError()
    {
        var result = await _handler.HandleAsync(
            new CreateMemberCommand("Ana", "Pop", "invalid", "StrongPassword1!"),
            CancellationToken.None);

        result.Error.Should().Be(Error.Validation("A valid email is required."));
    }

    [Fact]
    public async Task DuplicateEmail_ReturnsConflict()
    {
        await _handler.HandleAsync(
            new CreateMemberCommand("Ana", "Pop", "ana@campus.ro", "StrongPassword1!"),
            CancellationToken.None);

        var result = await _handler.HandleAsync(
            new CreateMemberCommand("Maria", "Ionescu", "ANA@campus.ro", "StrongPassword1!"),
            CancellationToken.None);

        result.Error.Should().Be(Error.Conflict("A member with email 'ana@campus.ro' already exists."));
    }

    [Fact]
    public async Task RepositoryInfrastructureFailure_IsNotConvertedToConflict()
    {
        _repository.AddException = new InvalidOperationException("Database is unavailable.");

        var act = () => _handler.HandleAsync(
            new CreateMemberCommand("Ana", "Pop", "ana@campus.ro", "StrongPassword1!"),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Database is unavailable.");
    }

    [Fact]
    public async Task RepositoryRejectingInsert_ReturnsConflict()
    {
        _repository.RejectAdds = true;

        var result = await _handler.HandleAsync(
            new CreateMemberCommand("Ana", "Pop", "ana@campus.ro", "StrongPassword1!"),
            CancellationToken.None);

        result.Error.Should().Be(Error.Conflict("A member with this Id already exists."));
    }
}
