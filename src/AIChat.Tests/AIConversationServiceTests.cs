using _01_AI_Chat.Infrastructure.AI;
using _01_AI_Chat.Interfaces;
using _01_AI_Chat.Services;
using _01_AI_Chat.Services.Exceptions;
using AIChat.Tests.Fakes;
using Microsoft.Extensions.AI;

namespace AIChat.Tests;

public class AIConversationServiceTests
{
    [Fact]
    public async Task SendMessageAsync_QuestionUsesEntireBudget_SendsOnlyQuestion()
    {
        // Arrange
        var tokenCounts = new Dictionary<string, int>
        {
            { "Previous question", 100 },
            { "Previous answer", 100 },
            { "New question", 1000 }
        };

        ITokenCounter tokenCounter = new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        conversationManager.AddExchange(new ChatMessage(ChatRole.User, "Previous question"),
                                        new[]
                                        {
                                            new ChatMessage(ChatRole.Assistant, "Previous answer")
                                        });

        var contextManager = new ConversationContextManager(tokenCounter);

        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "New answer"));

        var capturingClient = new CapturingChatClient(new UnusedChatClient(), response);

        var service = new AIConversationService(capturingClient,
                                                conversationManager,
                                                contextManager,
                                                tokenCounter);

        // Act
        string result = await service.SendMessageAsync("New question");

        // Assert: Only the new question was sent.
        Assert.Equal(1, capturingClient.CallCount);
        Assert.Single(capturingClient.ReceivedMessages);
        Assert.Equal("New question", capturingClient.ReceivedMessages[0].Text);

        // Assert: The full conversation history was preserved.
        var history = conversationManager.GetMessages();

        Assert.Equal(4, history.Count);
        Assert.Equal("Previous question", history[0].Text);
        Assert.Equal("Previous answer", history[1].Text);
        Assert.Equal("New question", history[2].Text);
        Assert.Equal("New answer", history[3].Text);

        Assert.Equal("New answer", result);
    }

    [Fact]
    public async Task SendMessageAsync_PartialBudget_SelectsRecentHistory()
    {
        // Arrange
        var tokenCounts = new Dictionary<string, int>
    {
        { "Previous question 1", 200 },
        { "Previous answer 1", 200 },
        { "Previous question 2", 150 },
        { "Previous answer 2", 150 },
        { "New question", 400 }
    };

        ITokenCounter tokenCounter =
            new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        conversationManager.AddExchange(
            new ChatMessage(ChatRole.User, "Previous question 1"),
            new[]
            {
            new ChatMessage(ChatRole.Assistant, "Previous answer 1")
            });

        conversationManager.AddExchange(
            new ChatMessage(ChatRole.User, "Previous question 2"),
            new[]
            {
            new ChatMessage(ChatRole.Assistant, "Previous answer 2")
            });

        var contextManager = new ConversationContextManager(tokenCounter);

        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "New answer"));

        var capturingClient = new CapturingChatClient(new UnusedChatClient(), response);

        var service = new AIConversationService(capturingClient, conversationManager, contextManager, tokenCounter);

        // Act
        string result = await service.SendMessageAsync("New question");

        // Assert: Only selected history is sent.
        Assert.Equal(1, capturingClient.CallCount);

        Assert.Equal(new[]
                        {
                        "Previous answer 1",
                        "Previous question 2",
                        "Previous answer 2",
                        "New question"
                        },
                        capturingClient.ReceivedMessages.Select(m => m.Text));

        // Assert: Complete history is preserved.
        var history = conversationManager.GetMessages();

        Assert.Equal(6, history.Count);
        Assert.Equal("Previous question 1", history[0].Text);
        Assert.Equal("New question", history[4].Text);
        Assert.Equal("New answer", history[5].Text);

        Assert.Equal("New answer", result);
    }

    [Fact]
    public async Task SendMessageAsync_QuestionExceedsBudget_RejectsWithoutCallingAI()
    {
        // Arrange
        var tokenCounts = new Dictionary<string, int>
                            {
                                { "Previous question", 100 },
                                { "Previous answer", 100 },
                                { "Oversized question", 1200 }
                            };

        ITokenCounter tokenCounter = new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        conversationManager.AddExchange(
                                new ChatMessage(ChatRole.User, "Previous question"),
                                new[]
                                {
                                new ChatMessage(ChatRole.Assistant, "Previous answer")
                                });

        var contextManager = new ConversationContextManager(tokenCounter);

        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "New answer"));

        var capturingClient = new CapturingChatClient(new UnusedChatClient(), response);

        var service = new AIConversationService(capturingClient, conversationManager, contextManager, tokenCounter);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.SendMessageAsync("Oversized question"));

        // Assert
        Assert.Equal("userMessage", exception.ParamName);

        // The AI provider must not be called.
        Assert.Equal(0, capturingClient.CallCount);

        // Existing history must remain unchanged.
        var history = conversationManager.GetMessages();

        Assert.Equal(2, history.Count);
        Assert.Equal("Previous question", history[0].Text);
        Assert.Equal("Previous answer", history[1].Text);
    }

    [Fact]
    public async Task SendMessageAsync_ProviderFails_DoesNotModifyHistory()
    {
        // Arrange
        var tokenCounts = new Dictionary<string, int>
                                    {
                                        { "Previous question", 100 },
                                        { "Previous answer", 100 },
                                        { "New question", 200 }
                                    };

        ITokenCounter tokenCounter =
            new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        conversationManager.AddExchange(
                                        new ChatMessage(ChatRole.User, "Previous question"),
                                        new[]
                                        {
                                        new ChatMessage(ChatRole.Assistant, "Previous answer")
                                        });

        var contextManager = new ConversationContextManager(tokenCounter);

        var failingClient = new AlwaysFailingChatClient(new UnusedChatClient());

        var service = new AIConversationService(
                                                failingClient,
                                                conversationManager,
                                                contextManager,
                                                tokenCounter);

        // Act & Assert
        await Assert.ThrowsAsync<TestClientResultException>(() => service.SendMessageAsync("New question"));

        Assert.Equal(1, failingClient.CallCount);

        var history = conversationManager.GetMessages();

        Assert.Equal(2, history.Count);
        Assert.Equal("Previous question", history[0].Text);
        Assert.Equal("Previous answer", history[1].Text);
    }

    [Fact]
    public async Task SendMessageAsync_EntireBudgetWithSystemMessage_ThrowsException()
    {
        // Arrange
        var tokenCounts = new Dictionary<string, int>
        {
            { "System instruction", 10 },
            { "New question", 1000 }
        };

        ITokenCounter tokenCounter = new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        conversationManager.AddMessage(new ChatMessage(ChatRole.System, "System instruction"));

        var contextManager = new ConversationContextManager(tokenCounter);

        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "New answer"));

        var capturingClient = new CapturingChatClient(new UnusedChatClient(), response);

        var service = new AIConversationService(capturingClient,
                                                conversationManager,
                                                contextManager,
                                                tokenCounter);

        // Act
        var exception = await Assert.ThrowsAsync<TokenBudgetExceededException>(
                            () => service.SendMessageAsync("New question"));

        // Assert
        Assert.Equal("Insufficient token budget for required system messages.", exception.Message);

        // Verify the AI provider was never called.
        Assert.Equal(0, capturingClient.CallCount);

        // Verify original history remains unchanged.
        var history = conversationManager.GetMessages();

        Assert.Single(history);
        Assert.Equal(ChatRole.System, history[0].Role);
        Assert.Equal("System instruction", history[0].Text);
    }

    [Fact]
    public async Task SendMessageStreamingAsync_ReturnsExpectedFragments()
    {
        // Arrange
        var tokenCounts = new Dictionary<string, int>
        {
            { "Say hello", 2 }
        };

        ITokenCounter tokenCounter = new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        var contextManager = new ConversationContextManager(tokenCounter);

        var streamingClient = new StreamingFakeChatClient(new UnusedChatClient());

        var service = new AIConversationService(streamingClient,
                                                conversationManager,
                                                contextManager,
                                                tokenCounter);

        // Act
        var fragments = new List<string>();

        await foreach (var fragment in
            service.SendMessageStreamingAsync("Say hello"))
        {
            fragments.Add(fragment);
        }

        // Assert
        Assert.Equal("Hello World!", string.Concat(fragments));
        Assert.Equal(
            new[] { "Hello", " ", "World!" },
            fragments);


        var history = conversationManager.GetMessages();
        Assert.Equal(2, history.Count);
        Assert.Equal("Say hello", history[0].Text);
        Assert.Equal("Hello World!", history[1].Text);

        Assert.Equal(ChatRole.User, history[0].Role);
        Assert.Equal(ChatRole.Assistant, history[1].Role);
    }

    [Fact]
    public async Task SendMessageStreamingAsync_WhenStreamFails_DoesNotCommitExchange()
    {
        // Arrange
        // Arrange
        var tokenCounts = new Dictionary<string, int>
        {
            { "Say hello", 2 }
        };

        ITokenCounter tokenCounter = new ConfigurableFakeTokenCounter(tokenCounts);

        var conversationManager = new ConversationManager();

        var contextManager = new ConversationContextManager(tokenCounter);

        var failingStreamClient = new FailingStreamingChatClient(new UnusedChatClient());

        var service = new AIConversationService(failingStreamClient,
                                                conversationManager,
                                                contextManager,
                                                tokenCounter);


        // Act & Assert
        await Assert.ThrowsAsync<FakeServiceUnavailableException>(
            async () =>
            {
                await foreach (var fragment in service.SendMessageStreamingAsync("Say hello"))
                {
                    // Consume the stream to trigger the exception.
                }
            });

        Assert.Empty(conversationManager.GetMessages());
    }

    [Fact]
    public async Task SendMessageAsync_RequiredMessagesExceedBudget_ThrowsException()
    {
        // Arrange
        var tokenCounter = new TokenCounter();
        var contextManager = new ConversationContextManager(tokenCounter);
        var conversationManager = new ConversationManager();

        string systemPrompt = new string('A', 4000);

        conversationManager.AddMessage(
            new ChatMessage(ChatRole.System, systemPrompt));

        // Create a fake AI client. No real API calls.
        var response = new ChatResponse(
            new ChatMessage(ChatRole.Assistant, "Test response"));

        var capturingClient = new CapturingChatClient(new UnusedChatClient(),response);

        var service = new AIConversationService(capturingClient,
                                                conversationManager,
                                                contextManager,
                                                tokenCounter);

        // Act & Assert
        await Assert.ThrowsAsync<TokenBudgetExceededException>(() => service.SendMessageAsync("Hello"));

        // Verify that the AI client was never called.
        Assert.Equal(0, capturingClient.CallCount);

        // Verify that the original history remains unchanged.
        var history = conversationManager.GetMessages();

        Assert.Single(history);
        Assert.Equal(ChatRole.System, history[0].Role);
        Assert.Equal(systemPrompt, history[0].Text);
    }
}