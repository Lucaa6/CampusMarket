using System;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Shared;
using CampusMarket.Tests.Fakes;
using FluentAssertions;
using Xunit;

namespace CampusMarket.Tests.Features.Listings.CreateListing;

public sealed class CreateListingHandlerTests
{
    private readonly FakeListingRepository _repository = new();
    private readonly FakeMemberRepository _memberRepository = new();
    private readonly CreateListingHandler _handler;
    private readonly Guid _validSellerId;

    public CreateListingHandlerTests()
    {
        // 1. Creăm un vânzător valid și îl adăugăm în "baza de date" din memorie
        var validSeller = new Member("Ion", "Popescu", "ion@campus.ro", null);
        _validSellerId = validSeller.Id;
        
        // Adăugăm vânzătorul în repo-ul fake ca handler-ul să îl poată găsi
        _memberRepository.Add(validSeller); 

        // 2. Instanțiem handler-ul cu toate dependințele
        _handler = new CreateListingHandler(_repository, _memberRepository, TimeProvider.System);
    }

    // Nu mai este static, pentru că folosește _validSellerId al clasei instanțiate
    private CreateListingCommand ValidCommand() =>
        new(_validSellerId, "Calculus", "Books", ListingCondition.Good, 12, 50m, "RON");

    [Fact]
    public void Given_ValidCommand_When_Handling_Then_ReturnsDraftListing()
    {
        // Arrange
        var command = ValidCommand();

        // Act
        var result = _handler.Handle(command);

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
    public void Given_ValidCommand_When_Handling_Then_ListingIsStored()
    {
        // Arrange
        var command = ValidCommand();

        // Act
        var result = _handler.Handle(command);

        // Assert
        _repository.GetById(result.Value!.Id).Should().NotBeNull();
    }

    [Fact]
    public void Given_EmptySellerId_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = ValidCommand() with { SellerId = Guid.Empty };

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Validation("SellerId cannot be empty."));
    }

    [Fact]
    public void Given_BlankTitle_When_Handling_Then_ReturnsValidationErrorAndStoresNothing()
    {
        // Arrange
        var command = ValidCommand() with { Title = "  " };

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Validation("Title cannot be empty."));
        _repository.GetAll().Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Given_NonPositivePrice_When_Handling_Then_ReturnsValidationError(int price)
    {
        // Arrange
        var command = ValidCommand() with { Price = price };

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Validation("Price amount must be greater than zero."));
    }

    [Fact]
    public void Given_BlankCurrency_When_Handling_Then_ReturnsValidationError()
    {
        // Arrange
        var command = ValidCommand() with { Currency = " " };

        // Act
        var result = _handler.Handle(command);

        // Assert
        result.Error.Should().Be(Error.Validation("Currency cannot be empty."));
    }

    [Fact]
    public void Given_RepositoryRejectsAdd_When_Handling_Then_ReturnsConflictError()
    {
        // Arrange
        _repository.RejectAdds = true;

        // Act
        var result = _handler.Handle(ValidCommand());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Error.Conflict("A listing with this Id already exists."));
    }
}