using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Fakes;

namespace CampusMarket.Tests.Features.Listings.CreateListing;

public sealed class CreateListingHandlerTests : IAsyncLifetime
{
    private readonly FakeListingRepository _repository = new();
    private readonly FakeMemberRepository _memberRepository = new();
    private readonly Member _validSeller = new("Ion", "Popescu", "ion@campus.ro", "hashed-password");
    private readonly CreateListingHandler _handler;

    public CreateListingHandlerTests()
    {
        _handler = new CreateListingHandler(_repository, _memberRepository, new FakeClock());
    }

    // A valid seller must exist, otherwise the handler answers "Seller not found."
    public Task InitializeAsync() => _memberRepository.AddAsync(_validSeller);

    public Task DisposeAsync() => Task.CompletedTask;

    private CreateListingCommand ValidCommand() =>
        new(_validSeller.Id, "Calculus", "Books", ListingCondition.Good, 12, 50m, "RON");

    [Fact]
    public async Task Given_ValidCommand_When_Handling_Then_ReturnsDraftListing()
    {
        // Arrange
        var command = ValidCommand();

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new
        {
            command.SellerId,
            Title = "Calculus",
            Category = "Books",
            Status = ListingStatus.Draft,
            Version = 1,
            AskingPrice = new { Amount = 50m, Currency = "RON" }
        });
    }

    [Fact]
    public async Task Given_ValidCommand_When_Handling_Then_ReturnsIdOfNewListing()
    {
        // Arrange
        var command = ValidCommand();

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Given_EmptySellerId_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = ValidCommand() with { SellerId = Guid.Empty };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("SellerId cannot be empty."));
    }

    [Fact]
    public async Task Given_UnknownSeller_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = ValidCommand() with { SellerId = TestIds.Unknown };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("Seller not found."));
    }

    [Fact]
    public async Task Given_BlankTitle_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = ValidCommand() with { Title = "  " };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("Title cannot be empty."));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Given_NonPositivePrice_When_Handling_Then_ReturnsValidationError(int price)
    {
        // Arrange
        var command = ValidCommand() with { Price = price };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("Price amount must be greater than zero."));
    }

    [Fact]
    public async Task Given_BlankCurrency_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = ValidCommand() with { Currency = " " };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("Currency cannot be empty."));
    }

    [Fact]
    public async Task Given_RepositoryRejectsAdd_When_Handling_Then_ReturnsConflictError()
    {
        // Arrange
        _repository.RejectAdds = true;

        // Act
        var result = await _handler.HandleAsync(ValidCommand(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A listing with this Id already exists."));
    }
}
