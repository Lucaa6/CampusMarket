/*using CampusMarket.Features.Members.DeleteMember;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.DeleteMember;

public sealed class DeleteMemberHandlerTests
{
    private readonly FakeMemberRepository _repository = new();
    private readonly DeleteMemberHandler _handler;

    public DeleteMemberHandlerTests()
    {
        _handler = new DeleteMemberHandler(_repository);
    }

    [Fact]
    public void Given_ExistingMember_When_Deleting_Then_ReturnsSuccess()
    {
        // Arrange
        var member = MemberBuilder.Create();
        _repository.Add(member);

        // Act
        var result = _handler.Handle(new DeleteMemberCommand(member.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Given_ExistingMember_When_Deleting_Then_MemberIsRemoved()
    {
        // Arrange
        var member = MemberBuilder.Create();
        _repository.Add(member);

        // Act
        _handler.Handle(new DeleteMemberCommand(member.Id));

        // Assert
        _repository.GetById(member.Id).Should().BeNull();
    }

    [Fact]
    public void Given_UnknownId_When_Deleting_Then_ReturnsNotFoundError()
    {
        // Arrange
        var command = new DeleteMemberCommand(Guid.NewGuid());

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Member not found."));
    }
}
*/