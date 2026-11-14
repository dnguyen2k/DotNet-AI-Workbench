using Microsoft.Extensions.AI;

namespace AIChat.Tests;

public sealed class RecoveringChatClient : DelegatingChatClient
{
    private readonly ChatResponse _response;

    public int CallCount { get; private set; }

    public RecoveringChatClient(IChatClient innerClient, ChatResponse response) : base(innerClient)
    {
        _response = response;
    }

    public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
                                                        ChatOptions? options = null,
                                                        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        CallCount++;

        if (CallCount <= 2)
        {
            throw new TestClientResultException(503);
        }

        return Task.FromResult(_response);
    }
}