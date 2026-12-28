using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.AI;

namespace _01_AI_Chat.Infrastructure.AI
{

    internal sealed class UnusedChatClient : IChatClient
    {
        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
                                                    ChatOptions? options = null,
                                                    CancellationToken cancellationToken = default)
                                            => throw new InvalidOperationException("Inner client must not be called.");

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
                                                                                ChatOptions? options = null,
                                                                                CancellationToken cancellationToken = default)
                                            => throw new InvalidOperationException("Streaming must not be called.");

        public object? GetService(Type serviceType, object? serviceKey = null)
            => null;

        public void Dispose() { }
    }
}
