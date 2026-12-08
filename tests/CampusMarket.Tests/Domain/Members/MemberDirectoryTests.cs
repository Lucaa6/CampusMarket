/*using CampusMarket.Domain.Members;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Domain.Members;

public sealed class MemberDirectoryTests
{
    private readonly FakeMemberRepository _repository = new();
    private readonly MemberDirectory _directory;

    public MemberDirectoryTests()
    {
        _directory = new MemberDirectory(_repository);
    }

    [Fact]
    public void Given_NullRepository_When_Creating_Then_ThrowsArgumentNullException()
    {
        // Arrange
        IMemberRepository? repository = null;

        // Act
        var act = () => new MemberDirectory(repository!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    // ---------- Register ----------

    [Fact]
    public void Given_NewEmail_When_Registering_Then_ReturnsAndStoresMember()
    {
        // Arrange
        var email = "Ana@Campus.ro";

        // Act
        var member = _directory.Register("Ana", "Pop", email);

        // Assert
        member.Email.Should().Be("ana@campus.ro");
        _repository.GetById(member.Id).Should().BeSameAs(member);
    }

    [Fact]
    public void Given_EmailAlreadyUsed_When_Registering_Then_ThrowsDuplicateEmail()
    {
        // Arrange
        _directory.Register("Ana", "Pop", "ana@campus.ro");

        // Act
        var act = () => _directory.Register("Maria", "Ionescu", "ANA@campus.ro");

        // Assert
        act.Should().ThrowExactly<DuplicateEmailException>();
    }

    [Fact]
    public void Given_DuplicateEmail_When_Registering_Then_SecondMemberIsNotStored()
    {
        // Arrange
        _directory.Register("Ana", "Pop", "ana@campus.ro");

        // Act
        var act = () => _directory.Register("Maria", "Ionescu", "ana@campus.ro");

        // Assert
        act.Should().Throw<DuplicateEmailException>();
        _repository.GetAll().Should().HaveCount(1);
    }

    [Fact]
    public void Given_InvalidData_When_Registering_Then_ThrowsArgumentExceptionAndStoresNothing()
    {
        // Arrange
        var invalidEmail = "invalid";

        // Act
        var act = () => _directory.Register("Ana", "Pop", invalidEmail);

        // Assert
        act.Should().Throw<ArgumentException>();
        _repository.GetAll().Should().BeEmpty();
    }

    [Fact]
    public void Given_RepositoryRejectsAdd_When_Registering_Then_ThrowsInvalidOperation()
    {
        // Arrange
        _repository.RejectAdds = true;

        // Act
        var act = () => _directory.Register("Ana", "Pop", "ana@campus.ro");

        // Assert
        act.Should().ThrowExactly<InvalidOperationException>().WithMessage("A member with this Id already exists.");
    }

    // ---------- ChangeProfile ----------

    [Fact]
    public void Given_UnknownId_When_ChangingProfile_Then_ReturnsNull()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var result = _directory.ChangeProfile(unknownId, "Ana", "Pop", "ana@campus.ro");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Given_ExistingMember_When_ChangingProfile_Then_ReturnsUpdatedMember()
    {
        // Arrange
        var member = _directory.Register("Ana", "Pop", "ana@campus.ro");

        // Act
        var result = _directory.ChangeProfile(member.Id, "Maria", "Ionescu", "maria@campus.ro");

        // Assert
        result.Should().BeSameAs(member);
        _repository.GetById(member.Id)!.Email.Should().Be("maria@campus.ro");
        member.FirstName.Should().Be("Maria");
    }

    [Fact]
    public void Given_OwnCurrentEmail_When_ChangingProfile_Then_Succeeds()
    {
        // Arrange
        var member = _directory.Register("Ana", "Pop", "ana@campus.ro");

        // Act
        var result = _directory.ChangeProfile(member.Id, "Anca", "Pop", "ana@campus.ro");

        // Assert
        result!.FirstName.Should().Be("Anca");
    }

    [Fact]
    public void Given_EmailOfAnotherMember_When_ChangingProfile_Then_ThrowsDuplicateEmail()
    {
        // Arrange
        _directory.Register("Ana", "Pop", "ana@campus.ro");
        var other = _directory.Register("Maria", "Ionescu", "maria@campus.ro");

        // Act
        var act = () => _directory.ChangeProfile(other.Id, "Maria", "Ionescu", "ANA@campus.ro");

        // Assert
        act.Should().ThrowExactly<DuplicateEmailException>();
    }

    [Fact]
    public void Given_InvalidData_When_ChangingProfile_Then_ThrowsArgumentException()
    {
        // Arrange
        var member = _directory.Register("Ana", "Pop", "ana@campus.ro");

        // Act
        var act = () => _directory.ChangeProfile(member.Id, " ", "Pop", "ana@campus.ro");

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("First name cannot be empty.");
    }
}
*/