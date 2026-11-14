using Microsoft.Extensions.AI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Infrastructure.AI
{
    public sealed class FakeClientChat : DelegatingChatClient
    {
        private int _attemptCount = 0;

        public FakeClientChat(IChatClient innerClient) : base(innerClient) 
        { 
        }

        public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, 
                                                                        ChatOptions? options = null, 
                                                                        CancellationToken cancellationToken = default)
        {
            _attemptCount++;

            Console.WriteLine($"FakeChatClient attempt: {_attemptCount}");



            if (_attemptCount <= 2)
            {
                throw new FakeServiceUnavailableException();
            }

            return base.GetResponseAsync(
                messages,
                options,
                cancellationToken);
        }
    }


    public sealed class FakeServiceUnavailableException : ClientResultException
    {
        public FakeServiceUnavailableException()
            : base("Simulated HTTP 503 Service Unavailable")
        {
            Status = 503;
        }
    }
}
