using _01_AI_Chat.Infrastructure.AI;
using _01_AI_Chat.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AIChat.Tests;

public class ResilientChatClientTests
{

    [Fact]
    public async Task GetResponseAsync_WhenRetriesExhausted_ThrowsAfterThreeCalls()
    {
        // Arrange
        var fake = new AlwaysFailingChatClient(new UnusedChatClient());

        using var client = new ResilientChatClient(
                                        fake,
                                        NullLogger<ResilientChatClient>.Instance);

        ChatMessage[] messages =
        [
            new(ChatRole.User, "Test request")
        ];

        // Act and assert: the final exception reaches the caller.
        await Assert.ThrowsAsync<TestClientResultException>(
            () => client.GetResponseAsync(messages));

        // Assert: one initial attempt plus two retries.
        Assert.Equal(3, fake.CallCount);
    }

    [Fact]
    public async Task GetResponseAsync_WhenUnauthorized_ThrowsAfterOneCall()
    {
        // Arrange
        var fake = new AlwaysFailingChatClient(
                                    new UnusedChatClient(),
                                    statusCode: 401);

        using var client = new ResilientChatClient(
                                    fake,
                                    NullLogger<ResilientChatClient>.Instance);

        ChatMessage[] messages =
        [
            new(ChatRole.User, "Test request")
        ];

        // Act
        TestClientResultException exception =
            await Assert.ThrowsAsync<TestClientResultException>(
                () => client.GetResponseAsync(messages));

        // Assert
        Assert.Equal(401, exception.Status);
        Assert.Equal(1, fake.CallCount);
    }

    [Fact]
    public async Task GetResponseAsync_WhenThirdCallSucceeds_ReturnsResponse()
    {
        // Arrange
        var expectedResponse = new ChatResponse(
                                        new ChatMessage(ChatRole.Assistant, "Test recommendation."));

        var fake = new RecoveringChatClient(new UnusedChatClient(), expectedResponse);

        using var client = new ResilientChatClient(fake, NullLogger<ResilientChatClient>.Instance);

        ChatMessage[] messages =
        [
            new(ChatRole.User, "Test request")
        ];

        // Act
        ChatResponse response = await client.GetResponseAsync(messages);

        // Assert
        Assert.Equal(3, fake.CallCount);
        Assert.Same(expectedResponse, response);
    }

    [Fact]
    public async Task GetResponseAsync_WhenAlreadyCanceled_MakesNoAttempts()
    {
        // Arrange
        var fake = new AlwaysFailingChatClient(new UnusedChatClient());

        using var client = new ResilientChatClient(fake, NullLogger<ResilientChatClient>.Instance);

        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();

        ChatMessage[] messages =
        [
            new(ChatRole.User, "Test request")
        ];

        // Act and assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetResponseAsync(
                                                                                    messages,
                                                                                    cancellationToken: cancellationSource.Token));

        Assert.Equal(0, fake.CallCount);
    }


    [Fact]
    public void AddExchange_ValidMessages_SavesCompleteExchange()
    {
        // Arrange
        var manager = new ConversationManager();

        var userMessage = new ChatMessage(
                                    ChatRole.User,
                                    "What is dependency injection?");

        var assistantMessages = new List<ChatMessage>
        {
            new(ChatRole.Assistant,
                "Dependency injection provides dependencies.")
        };

        // Act
        manager.AddExchange(userMessage, assistantMessages);

        var history = manager.GetMessages();

        // Assert
        Assert.Equal(2, history.Count);
        Assert.Equal(ChatRole.User, history[0].Role);
        Assert.Equal(ChatRole.Assistant, history[1].Role);
    }

    [Fact]
    public void AddExchange_NullAssistantMessage_DoesNotModifyHistory()
    {
        // Arrange
        var manager = new ConversationManager();

        var userMessage = new ChatMessage(
            ChatRole.User,
            "What is dependency injection?");

        manager.AddExchange(
            userMessage,
            new[]
            {
            new ChatMessage(ChatRole.Assistant, "First response")
            });

        // Verify initial state.
        Assert.Equal(2, manager.GetMessages().Count);

        // Act and Assert
        Assert.Throws<ArgumentException>(() =>
        {
            manager.AddExchange(
                userMessage,
                new List<ChatMessage> { null! });
        });

        // Existing history must remain unchanged.
        Assert.Equal(2, manager.GetMessages().Count);
    }

}
