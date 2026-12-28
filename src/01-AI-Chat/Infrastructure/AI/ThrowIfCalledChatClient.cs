using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Infrastructure.AI
{
    public sealed class ThrowIfCalledChatClient : DelegatingChatClient
    {
        public ThrowIfCalledChatClient(IChatClient innerClient)
            : base(innerClient)
        {
        }

        public override Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException(
                "AI client should not be called for an invalid request.");
        }
    }
}
