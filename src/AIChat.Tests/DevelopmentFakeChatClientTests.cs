using AIWorkbench.Infrastructure;
using Microsoft.Extensions.AI;
using System.Text;
using Xunit;

namespace AIChat.Tests;

public class DevelopmentFakeChatClientTests
{
    [Theory]
    [InlineData("HELLO!", "Welcome to AI Workbench")]
    [InlineData("What is dependency injection?",
                "Dependency injection is a design pattern")]
    [InlineData("What is Angular?", "predefined responses")]
    public async Task GetResponseAsync_ReturnsExpectedResponse(
        string input,
        string expectedText)
    {
        using var client = new DevelopmentFakeChatClient();

        var messages = new[]
        {
            new ChatMessage(ChatRole.User, input)
        };

        var response = await client.GetResponseAsync(messages);

        Assert.Contains(expectedText, response.Text);
    }

    [Fact]
    public async Task GetResponseAsync_UsesLatestUserMessage()
    {
        using var client = new DevelopmentFakeChatClient();

        var messages = new[]
        {
            new ChatMessage(ChatRole.User, "Hello"),
            new ChatMessage(ChatRole.Assistant, "Welcome"),
            new ChatMessage(ChatRole.User, "Explain Agentic AI")
        };

        var response = await client.GetResponseAsync(messages);

        Assert.Contains(
            "Agentic AI describes systems",
            response.Text);
    }

    [Fact]
    public async Task StreamingResponse_MatchesStandardResponse()
    {
        using var client = new DevelopmentFakeChatClient();

        var messages = new[]
        {
            new ChatMessage(ChatRole.User, "Hello")
        };

        var response = await client.GetResponseAsync(messages);

        var builder = new StringBuilder();

        await foreach (var update in
            client.GetStreamingResponseAsync(messages))
        {
            builder.Append(update.Text);
        }

        Assert.Equal(response.Text, builder.ToString());
    }

    [Fact]
    public async Task GetResponseAsync_RespectsCancellation()
    {
        using var client = new DevelopmentFakeChatClient();
        using var cts = new CancellationTokenSource();

        cts.Cancel();

        var messages = new[]
        {
            new ChatMessage(ChatRole.User, "Hello")
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetResponseAsync(
                messages,
                cancellationToken: cts.Token));
    }
}
