/*using CampusMarket.Domain.Members;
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
    public void Given_ValidCommand_When_Handling_Then_ReturnsNormalizedMember()
    {
        // Arrange
        var command = new CreateMemberCommand(" Ana ", " Pop ", "Ana@Campus.ro");

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new { FirstName = "Ana", LastName = "Pop", Email = "ana@campus.ro" });
    }

    [Fact]
    public void Given_ValidCommand_When_Handling_Then_MemberIsStored()
    {
        // Arrange
        var command = new CreateMemberCommand("Ana", "Pop", "ana@campus.ro");

        // Act
        var result = _handler.Handle(command);

        // Assert
        _repository.GetById(result.Value!.Id).Should().NotBeNull();
    }

    [Fact]
    public void Given_InvalidEmail_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = new CreateMemberCommand("Ana", "Pop", "invalid");

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("A valid email is required."));
    }

    [Fact]
    public void Given_EmailAlreadyUsed_When_Handling_Then_ReturnsConflictError()
    {
        // Arrange
        _handler.Handle(new CreateMemberCommand("Ana", "Pop", "ana@campus.ro"));

        // Act
        var result = _handler.Handle(new CreateMemberCommand("Maria", "Ionescu", "ana@campus.ro"));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A member with email 'ana@campus.ro' already exists."));
    }

    [Fact]
    public void Given_RepositoryRejectsAdd_When_Handling_Then_ReturnsConflictError()
    {
        // Arrange
        _repository.RejectAdds = true;

        // Act
        var result = _handler.Handle(new CreateMemberCommand("Ana", "Pop", "ana@campus.ro"));

        // Assert
        result.Error.Should().Be(Error.Conflict("A member with this Id already exists."));
    }
}
*/