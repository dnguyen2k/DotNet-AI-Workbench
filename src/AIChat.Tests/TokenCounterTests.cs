using _01_AI_Chat.Services;
using Microsoft.Extensions.AI;
using Xunit;

namespace AIChat.Tests
{
    public class TokenCounterTests
    {
        [Fact]
        public void CountTokens_EmptyString_ReturnsZero()
        {
            // Arrange
            var tokenCounter = new TokenCounter();
            string input = string.Empty;

            // Act
            int result = tokenCounter.CountTokens(input);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void CountTokens_NullInput_ThrowsArgumentNullException()
        {
            // Arrange
            var tokenCounter = new TokenCounter();
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => tokenCounter.CountTokens(null!));
        }

        [Theory]
        [InlineData("", 0)]
        [InlineData("Hi", 1)]
        [InlineData("Test", 1)]
        [InlineData("Hello", 2)]
        [InlineData("Hello World", 3)]
        [InlineData("ABCDEFG", 2)]
        [InlineData("ABCDEFGH", 2)]
        [InlineData("ABCDEFGHI", 3)]
        public void CountTokens_ValidInput_ReturnsExpectedCount(string input, int expectedTokens)
        {
            // Arrange
            var tokenCounter = new TokenCounter();

            // Act
            int actualTokens = tokenCounter.CountTokens(input);

            // Assert
            Assert.Equal(expectedTokens, actualTokens);
        }

    }
}