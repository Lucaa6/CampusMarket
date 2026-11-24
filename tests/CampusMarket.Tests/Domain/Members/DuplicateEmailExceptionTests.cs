using CampusMarket.Domain.Members;

namespace CampusMarket.Tests.Domain.Members;

public sealed class DuplicateEmailExceptionTests
{
    [Fact]
    public void Given_Email_When_Creating_Then_MessageMentionsEmail()
    {
        // Arrange
        var email = "ana@campus.ro";

        // Act
        var exception = new DuplicateEmailException(email);

        // Assert
        exception.Message.Should().Be("A member with email 'ana@campus.ro' already exists.");
    }

    [Fact]
    public void Given_DuplicateEmailException_When_Inspecting_Then_IsRegistrationConflictButNotInfrastructureFailure()
    {
        // Arrange
        var exception = new DuplicateEmailException("ana@campus.ro");

        // Act
        var isRegistrationConflict = exception is MemberRegistrationConflictException;
        var isInvalidOperation = typeof(InvalidOperationException).IsAssignableFrom(exception.GetType());

        // Assert
        isRegistrationConflict.Should().BeTrue();
        isInvalidOperation.Should().BeFalse();
    }
}
