using _01_AI_Chat.Models;
using _01_AI_Chat.Validators;
using Xunit;

namespace AIChat.Tests;

public class TechnologyRecommendationValidatorTests
{
    [Fact]
    public void IsValid_WhenTechnologyIsWhitespace_ReturnsFalse()
    {
        // Arrange
        var validator = new TechnologyRecommendationValidator();

        var recommendation = new TechnologyRecommendation
        {
            Technology = "   ",
            Reason = "Test reason.",
            Confidence = 90
        };

        // Act
        bool result = validator.IsValid(recommendation);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void IsValid_ForConfidenceBoundary_ReturnsExpectedResult(
    int confidence,
    bool expected)
    {
        // Arrange
        var validator = new TechnologyRecommendationValidator();

        var recommendation = new TechnologyRecommendation
        {
            Technology = "SQL Server",
            Reason = "Test reason.",
            Confidence = confidence
        };

        // Act
        bool result = validator.IsValid(recommendation);

        // Assert
        Assert.Equal(expected, result);
    }
}