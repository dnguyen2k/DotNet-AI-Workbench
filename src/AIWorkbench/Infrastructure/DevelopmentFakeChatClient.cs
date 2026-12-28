using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;

namespace AIWorkbench.Infrastructure;

public sealed class DevelopmentFakeChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
                                                ChatOptions? options = null,
                                                CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var response = new ChatResponse(
            new ChatMessage(
                ChatRole.Assistant,
                "This is a simulated AI response from AIWorkbench."));

        return Task.FromResult(response);
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
                                                                                ChatOptions? options = null,
                                                                                [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        string[] fragments =
                            {
                                "Hello! ",
                                "This is a simulated ",
                                "streaming response ",
                                "from AIWorkbench."
                            };

        foreach (string fragment in fragments)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(250, cancellationToken);

            yield return new ChatResponseUpdate(
                ChatRole.Assistant,
                fragment);
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return null;
    }

    public void Dispose()
    {
    }
}