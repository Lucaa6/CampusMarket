/*using CampusMarket.Features.Members.GetMemberById;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.GetMemberById;

public sealed class GetMemberByIdHandlerTests
{
    private readonly FakeClock _clock = new();
    private readonly FakeMemberRepository _repository = new();
    private readonly GetMemberByIdHandler _handler;

    public GetMemberByIdHandlerTests()
    {
        _handler = new GetMemberByIdHandler(_repository);
    }

    [Fact]
    public void Given_ExistingMember_When_Querying_Then_ReturnsProfileWithCounters()
    {
        // Arrange
        var member = MemberBuilder.Create();
        member.ReserveListing(ListingBuilder.Active(), _clock.Now);
        member.AddFavorite(ListingBuilder.Active());
        member.AddFavorite(ListingBuilder.Active());
        _repository.Add(member);

        // Act
        var result = _handler.Handle(new GetMemberByIdQuery(member.Id));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new
        {
            member.Id,
            FirstName = "Ana",
            LastName = "Pop",
            Email = "ana.pop@campus.ro",
            ReservationsCount = 1,
            FavoritesCount = 2
        });
    }

    [Fact]
    public void Given_UnknownId_When_Querying_Then_ReturnsNotFoundError()
    {
        // Arrange
        var query = new GetMemberByIdQuery(Guid.NewGuid());

        // Act
        var result = _handler.Handle(query);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.NotFound("Member not found."));
    }

    [Fact]
    public void Given_ExistingMember_When_Querying_Then_StateIsNotChanged()
    {
        // Arrange
        var member = MemberBuilder.Create();
        _repository.Add(member);

        // Act
        _handler.Handle(new GetMemberByIdQuery(member.Id));

        // Assert
        _repository.GetAll().Should().ContainSingle().Which.Should().BeSameAs(member);
        member.Reservations.Should().BeEmpty();
    }
}
*/