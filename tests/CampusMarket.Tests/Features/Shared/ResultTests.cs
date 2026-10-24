using CampusMarket.Features.Shared;

namespace CampusMarket.Tests.Features.Shared;

public sealed class ResultTests
{
    // ---------- Result<T> ----------

    [Fact]
    public void Given_Value_When_CreatingSuccess_Then_ExposesValueAndNoError()
    {
        // Arrange
        var value = 42;

        // Act
        var result = Result<int>.Success(value);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Given_Error_When_CreatingFailure_Then_ExposesErrorAndNoValue()
    {
        // Arrange
        var error = Error.Conflict("boom");

        // Act
        var result = Result<string>.Failure(error);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void Given_Message_When_CreatingTypedValidation_Then_ErrorIsValidation()
    {
        // Arrange
        var message = "bad input";

        // Act
        var result = Result<int>.Validation(message);

        // Assert
        result.Error.Should().Be(new Error(ErrorType.Validation, "bad input"));
    }

    [Fact]
    public void Given_Message_When_CreatingTypedConflict_Then_ErrorIsConflict()
    {
        // Arrange
        var message = "taken";

        // Act
        var result = Result<int>.Conflict(message);

        // Assert
        result.Error.Should().Be(new Error(ErrorType.Conflict, "taken"));
    }

    [Fact]
    public void Given_NoMessage_When_CreatingTypedNotFound_Then_UsesDefaultMessage()
    {
        // Act
        var result = Result<int>.NotFound();

        // Assert
        result.Error.Should().Be(new Error(ErrorType.NotFound, "Resource not found."));
    }

    [Fact]
    public void Given_CustomMessage_When_CreatingTypedNotFound_Then_UsesIt()
    {
        // Arrange
        var message = "Listing not found.";

        // Act
        var result = Result<int>.NotFound(message);

        // Assert
        result.Error!.Message.Should().Be("Listing not found.");
    }

    [Fact]
    public void Given_Value_When_ConvertingImplicitly_Then_ResultIsSuccess()
    {
        // Arrange
        var value = "hello";

        // Act
        Result<string> result = value;

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void Given_Error_When_ConvertingImplicitly_Then_ResultIsFailure()
    {
        // Arrange
        var error = Error.NotFound();

        // Act
        Result<string> result = error;

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(error);
    }

    // ---------- Result (no value) ----------

    [Fact]
    public void Given_NoInput_When_CreatingSuccessWithoutValue_Then_HasNoError()
    {
        // Act
        var result = Result.Success();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Given_Error_When_CreatingFailureWithoutValue_Then_ExposesError()
    {
        // Arrange
        var error = Error.Conflict("boom");

        // Act
        var result = Result.Failure(error);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void Given_Message_When_CreatingValidationWithoutValue_Then_ErrorIsValidation()
    {
        // Arrange
        var message = "bad input";

        // Act
        var result = Result.Validation(message);

        // Assert
        result.Error.Should().Be(new Error(ErrorType.Validation, "bad input"));
    }

    [Fact]
    public void Given_Message_When_CreatingConflictWithoutValue_Then_ErrorIsConflict()
    {
        // Arrange
        var message = "taken";

        // Act
        var result = Result.Conflict(message);

        // Assert
        result.Error.Should().Be(new Error(ErrorType.Conflict, "taken"));
    }

    [Fact]
    public void Given_NoMessage_When_CreatingNotFoundWithoutValue_Then_UsesDefaultMessage()
    {
        // Act
        var result = Result.NotFound();

        // Assert
        result.Error.Should().Be(new Error(ErrorType.NotFound, "Resource not found."));
    }

    [Fact]
    public void Given_Error_When_ConvertingImplicitlyWithoutValue_Then_ResultIsFailure()
    {
        // Arrange
        var error = Error.Validation("bad");

        // Act
        Result result = error;

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(error);
    }
}
