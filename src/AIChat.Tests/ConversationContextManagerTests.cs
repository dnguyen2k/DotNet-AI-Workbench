using _01_AI_Chat.Interfaces;
using _01_AI_Chat.Services;
using _01_AI_Chat.Services.Exceptions;
using AIChat.Tests.Fakes;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIChat.Tests
{
    public class ConversationContextManagerTests
    {
        [Fact]
        public void SelectRecentMessages_TenMessages_ReturnsLastFourMessages()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            // Use LINQ to generate the list of messages.
            List<ChatMessage> history = Enumerable.Range(1, 10)
                                        .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                                        .ToList();

            // Act
            var response = contextManager.SelectRecentMessages(history, 4);

            // Assert
            Assert.Equal(4, response.Count);
            Assert.Equal("Message 7", response[0].Text);
            Assert.Equal("Message 10", response[3].Text);
            Assert.Equal(10, history.Count);

            Assert.Equal(new[] { "Message 7", "Message 8", "Message 9", "Message 10" }, response.Select(message => message.Text));
        }

        [Fact]
        public void SelectRecentMessages_ZeroMaxMessages_ThrowsException()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            List<ChatMessage> history = Enumerable.Range(1, 2)
                                        .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                                        .ToList();

            // Act and Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                contextManager.SelectRecentMessages(history, 0);
            });

            Assert.Equal("maxMessages", exception.ParamName);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-5)]
        public void SelectRecentMessages_NonPositiveMaxMessages_ThrowsException(int maxMessages)
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            var history = new List<ChatMessage>
        {
            new(ChatRole.User, "Message 1")
        };


            // Act and Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                contextManager.SelectRecentMessages(history, maxMessages);
            });

            Assert.Equal("maxMessages", exception.ParamName);
        }


        [Fact]
        public void SelectRecentMessages_NullHistory_ThrowsException()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            IReadOnlyList<ChatMessage> history = null!;

            // Act & Assert
            // Your implementation goes here.
            var exception = Assert.Throws<ArgumentNullException>(() =>
            {
                contextManager.SelectRecentMessages(history, 4);
            });
            Assert.Equal("history", exception.ParamName);
        }

        [Fact]
        public void SelectRecentMessages_FewerMessagesThanRequested_ReturnsAllMessages()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            List<ChatMessage> history = Enumerable.Range(1, 3)
                                        .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                                        .ToList();

            // Act
            var response = contextManager.SelectRecentMessages(history, 10);

            // Assert
            Assert.Equal(3, response.Count);

            Assert.Equal("Message 1", response[0].Text);
            Assert.Equal("Message 2", response[1].Text);
            Assert.Equal("Message 3", response[2].Text);

            Assert.Equal(3, history.Count);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_ThirtyTokens_ReturnsLastThreeMessages()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();

            var contextManager =
                new ConversationContextManager(tokenCounter);

            var history = Enumerable.Range(1, 5)
                .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                .ToList();

            // Act
            var result = contextManager.SelectMessagesWithinTokenBudget(
                history,
                30);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal("Message 3", result[0].Text);
            Assert.Equal("Message 4", result[1].Text);
            Assert.Equal("Message 5", result[2].Text);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_BudgetTooSmall_ReturnsEmpty()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();

            var contextManager =
                new ConversationContextManager(tokenCounter);

            var history = Enumerable.Range(1, 5)
                .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                .ToList();

            // Act
            var result = contextManager.SelectMessagesWithinTokenBudget(
                history, 5);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            // Verify original history remains unchanged.
            Assert.Equal(5, history.Count);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_ExactBudget_ReturnsOneMessage()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            var history = Enumerable.Range(1, 5)
                .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                .ToList();

            // Act
            var result = contextManager.SelectMessagesWithinTokenBudget(
                history, 10);

            // Assert
            Assert.Single(result);
            Assert.Equal("Message 5", result[0].Text);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_VariableTokens_ReturnsRecentMessages()
        {
            // Arrange
            var tokenCounts = new Dictionary<string, int>
            {
                { "Message 1", 100 },
                { "Message 2", 200 },
                { "Message 3", 500 },
                { "Message 4", 300 },
                { "Message 5", 400 }
            };

            ITokenCounter tokenCounter =
                new ConfigurableFakeTokenCounter(tokenCounts);

            var contextManager =
                new ConversationContextManager(tokenCounter);

            var history = Enumerable.Range(1, 5)
                .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                .ToList();

            // Act
            var result = contextManager.SelectMessagesWithinTokenBudget(
                history, 1000);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Message 4", result[0].Text);
            Assert.Equal("Message 5", result[1].Text);
            Assert.Equal(5, history.Count);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_NegativeTokens_ThrowsException()
        {
            // Arrange
            var tokenCounts = new Dictionary<string, int>
            {
                { "Message 1", 100 },
                { "Message 2", -50 },
                { "Message 3", 200 }
            };

            ITokenCounter tokenCounter =
                new ConfigurableFakeTokenCounter(tokenCounts);

            var contextManager =
                new ConversationContextManager(tokenCounter);

            var history = Enumerable.Range(1, 3)
                .Select(i => new ChatMessage(ChatRole.User, $"Message {i}"))
                .ToList();

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() =>
                contextManager.SelectMessagesWithinTokenBudget(history, 1000));

            Assert.Equal(
                "Token counter returned a negative token count.",
                exception.Message);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_PreservesSystemMessage()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();

            var contextManager =
                new ConversationContextManager(tokenCounter);

            var history = new List<ChatMessage>
            {
                new(ChatRole.System, "System instruction"),
                new(ChatRole.User, "Question 1"),
                new(ChatRole.Assistant, "Answer 1"),
                new(ChatRole.User, "Question 2")
            };

            // Act
            var result = contextManager.SelectMessagesWithinTokenBudget(history, 20);

            // Assert
            Assert.Equal(2, result.Count);

            Assert.Equal(ChatRole.System, result[0].Role);
            Assert.Equal("System instruction", result[0].Text);

            Assert.Equal(ChatRole.User, result[1].Role);
            Assert.Equal("Question 2", result[1].Text);

            // Verify original history remains intact.
            Assert.Equal(4, history.Count);

            Assert.Equal(ChatRole.System, history[0].Role);
            Assert.Equal("System instruction", history[0].Text);

            Assert.Equal(ChatRole.User, history[1].Role);
            Assert.Equal("Question 1", history[1].Text);

            Assert.Equal(ChatRole.Assistant, history[2].Role);
            Assert.Equal("Answer 1", history[2].Text);

            Assert.Equal(ChatRole.User, history[3].Role);
            Assert.Equal("Question 2", history[3].Text);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_SystemMessageTooLarge_ThrowsException()
        {
            // Arrange
            ITokenCounter tokenCounter = new FakeTokenCounter();

            var contextManager = new ConversationContextManager(tokenCounter);

            var history = new List<ChatMessage>
            {
                new(ChatRole.System, "System instruction"),
                new(ChatRole.User, "Question 1")
            };

            // Act
            var exception = Assert.Throws<TokenBudgetExceededException>(
                () => contextManager.SelectMessagesWithinTokenBudget(
                    history, 5));

            // Assert
            Assert.Equal(
                "Required system messages exceed the available token budget.",
                exception.Message);

            // Verify original history remains unchanged.
            Assert.Equal(2, history.Count);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_ExceedsBudget_ExcludesOlderMessages()
        {
            // Arrange
            var tokenCounter = new TokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);
            var history = new List<ChatMessage>
            {
                new(ChatRole.System, "System"),
                new(ChatRole.User, "Hello"),
                new(ChatRole.Assistant, "Hi"),
                new(ChatRole.User, "ABCDEFGH")
            };

            int maxTokens = 5; // Set a token budget that will exclude some messages

            // Act
            var selectedMessages = contextManager.SelectMessagesWithinTokenBudget(history, maxTokens);
            // Assert
            Assert.Equal(3, selectedMessages.Count);
            Assert.Equal("System", selectedMessages[0].Text);
            Assert.Equal("Hi", selectedMessages[1].Text);
            Assert.Equal("ABCDEFGH", selectedMessages[2].Text);
        }

        [Fact]
        public void SelectMessagesWithinTokenBudget_SystemMessageExceedsBudget_ThrowsException()
        {
            // Arrange
            var tokenCounter = new TokenCounter();
            var contextManager = new ConversationContextManager(tokenCounter);

            var history = new List<ChatMessage>
            {
                new(ChatRole.System, "123456789012"),
                new(ChatRole.User, "Hello")
            };

            int maxTokens = 2;

            // Act & Assert
            // Your code goes here.
            Assert.Throws<TokenBudgetExceededException>(() => contextManager.SelectMessagesWithinTokenBudget(history, maxTokens));
        }
    }
}
