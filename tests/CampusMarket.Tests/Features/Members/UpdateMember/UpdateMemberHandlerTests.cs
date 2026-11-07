/*using CampusMarket.Domain.Members;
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
    public void Given_ExistingMember_When_Updating_Then_ReturnsUpdatedMember()
    {
        // Arrange
        var member = MemberBuilder.Create();
        _repository.Add(member);
        var command = new UpdateMemberCommand(member.Id, "Maria", "Ionescu", "Maria@Campus.ro");

        // Act
        var result = _handler.Handle(command);

        // Assert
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
    public void Given_UnknownId_When_Updating_Then_ReturnsNotFoundError()
    {
        // Arrange
        var command = new UpdateMemberCommand(Guid.NewGuid(), "Maria", "Ionescu", "maria@campus.ro");

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Member not found."));
    }

    [Fact]
    public void Given_InvalidEmail_When_Updating_Then_ReturnsValidationError()
    {
        // Arrange
        var member = MemberBuilder.Create();
        _repository.Add(member);
        var command = new UpdateMemberCommand(member.Id, "Maria", "Ionescu", "invalid");

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Validation("A valid email is required."));
    }

    [Fact]
    public void Given_EmailOfAnotherMember_When_Updating_Then_ReturnsConflictError()
    {
        // Arrange
        _repository.Add(MemberBuilder.Create(email: "ana@campus.ro"));
        var other = MemberBuilder.Create(email: "maria@campus.ro");
        _repository.Add(other);
        var command = new UpdateMemberCommand(other.Id, "Maria", "Ionescu", "ana@campus.ro");

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Conflict("A member with email 'ana@campus.ro' already exists."));
    }
}
*/