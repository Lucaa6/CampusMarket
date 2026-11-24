using CampusMarket.Domain.Reservations;
using CampusMarket.Features.Members.GetMyReservations;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Builders;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Members.GetMyReservations;

public sealed class GetMyReservationsHandlerTests
{
    private readonly FakeMemberRepository _members = new();
    private readonly FakeReservationRepository _reservations = new();
    private readonly FakeClock _clock = new();
    private readonly GetMyReservationsHandler _handler;

    public GetMyReservationsHandlerTests()
    {
        _handler = new GetMyReservationsHandler(_members, _reservations);
    }

    [Fact]
    public async Task Given_UnknownMember_When_Querying_Then_ReturnsNotFound()
    {
        // Arrange: a member id that was never added to the repository.
        var unknownMemberId = new Guid("11111111-1111-1111-1111-111111111111");

        // Act
        var result = await _handler.HandleAsync(
            new GetMyReservationsQuery(unknownMemberId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Given_MemberWithNoReservations_When_Querying_Then_ReturnsEmptyList()
    {
        // Arrange
        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        // Act
        var result = await _handler.HandleAsync(
            new GetMyReservationsQuery(member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(0);
        result.Value.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_MemberWithReservations_When_Querying_Then_ReturnsOnlyOwnReservationsMapped()
    {
        // Arrange
        var member = MemberBuilder.Create();
        await _members.AddAsync(member);

        var otherMember = MemberBuilder.Create(email: "other@campus.ro");
        await _members.AddAsync(otherMember);

        var listingId = new Guid("22222222-2222-2222-2222-222222222222");
        var ownReservation = new Reservation(member.Id, listingId, _clock.Now);
        _reservations.Seed(ownReservation);

        // A reservation belonging to a different buyer must not leak into the result.
        var otherListingId = new Guid("33333333-3333-3333-3333-333333333333");
        _reservations.Seed(new Reservation(otherMember.Id, otherListingId, _clock.Now));

        // Act
        var result = await _handler.HandleAsync(
            new GetMyReservationsQuery(member.Id), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Count.Should().Be(1);

        var item = result.Value.Items.Single();
        item.Id.Should().Be(ownReservation.Id);
        item.ListingId.Should().Be(listingId);
        item.CreatedAt.Should().Be(ownReservation.CreatedAt);
        item.ExpiresAt.Should().Be(ownReservation.ExpiresAt);
        item.Status.Should().Be(ReservationStatus.Active);
    }
}
