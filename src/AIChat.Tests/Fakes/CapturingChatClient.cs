using Microsoft.Extensions.AI;

namespace AIChat.Tests.Fakes;

public sealed class CapturingChatClient : DelegatingChatClient
{
    private readonly ChatResponse _response;

    public IReadOnlyList<ChatMessage> ReceivedMessages  { get; private set; } = Array.Empty<ChatMessage>();

    public int CallCount { get; private set; }

    public CapturingChatClient(IChatClient innerClient, ChatResponse response) : base(innerClient)
    {
        _response = response;
    }

    public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
                                                                                    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ReceivedMessages = messages.ToList().AsReadOnly();
        CallCount++;

        return Task.FromResult(_response);
    }
}