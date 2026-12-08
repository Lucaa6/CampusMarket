/*using CampusMarket.Features.Members.GetMembers;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.GetMembers;

public sealed class GetMembersHandlerTests
{
    private static readonly DateTimeOffset Earlier = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Later = new(2026, 1, 2, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeMemberRepository _repository = new();
    private readonly GetMembersHandler _handler;

    public GetMembersHandlerTests()
    {
        _handler = new GetMembersHandler(_repository);
    }

    private static Guid[] IdsOf(Result<GetMembersResponse> result) =>
        result.Value!.Items.Select(i => i.Id).ToArray();

    [Fact]
    public void Given_NoMembers_When_Querying_Then_ReturnsEmptyResponse()
    {
        // Arrange
        var query = new GetMembersQuery(null);

        // Act
        var result = _handler.Handle(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(0);
        result.Value.Items.Should().BeEmpty();
    }

    [Fact]
    public void Given_TwoMembers_When_QueryingWithoutFilter_Then_ReturnsOldestRegistrationFirst()
    {
        // Arrange
        var later = MemberBuilder.Create("later@campus.ro", Later);
        var earlier = MemberBuilder.Create("earlier@campus.ro", Earlier);
        _repository.Add(later);
        _repository.Add(earlier);

        // Act
        var result = _handler.Handle(new GetMembersQuery(null));

        // Assert
        result.Value!.Count.Should().Be(2);
        IdsOf(result).Should().Equal(earlier.Id, later.Id);
    }

    [Fact]
    public void Given_EmailFilterWithDifferentCaseAndSpaces_When_Querying_Then_ReturnsOnlyThatMember()
    {
        // Arrange
        var ana = MemberBuilder.Create("ana@campus.ro");
        _repository.Add(ana);
        _repository.Add(MemberBuilder.Create("maria@campus.ro"));

        // Act
        var result = _handler.Handle(new GetMembersQuery("  ANA@campus.ro "));

        // Assert
        IdsOf(result).Should().Equal(ana.Id);
    }

    [Fact]
    public void Given_BlankEmailFilter_When_Querying_Then_FilterIsIgnored()
    {
        // Arrange
        _repository.Add(MemberBuilder.Create("ana@campus.ro"));
        _repository.Add(MemberBuilder.Create("maria@campus.ro"));

        // Act
        var result = _handler.Handle(new GetMembersQuery("   "));

        // Assert
        result.Value!.Count.Should().Be(2);
    }

    [Fact]
    public void Given_UnknownEmail_When_Querying_Then_ReturnsEmptyResponse()
    {
        // Arrange
        _repository.Add(MemberBuilder.Create("ana@campus.ro"));

        // Act
        var result = _handler.Handle(new GetMembersQuery("nobody@campus.ro"));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(0);
    }

    [Fact]
    public void Given_ExistingMembers_When_Querying_Then_StateIsNotChanged()
    {
        // Arrange
        var member = MemberBuilder.Create();
        _repository.Add(member);

        // Act
        _handler.Handle(new GetMembersQuery(null));

        // Assert
        _repository.GetAll().Should().ContainSingle().Which.Should().BeSameAs(member);
    }
}
*/