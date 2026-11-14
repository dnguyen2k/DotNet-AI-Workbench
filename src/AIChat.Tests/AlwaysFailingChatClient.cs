using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.AI;
using System.ClientModel;

namespace AIChat.Tests
{
    public sealed class AlwaysFailingChatClient : DelegatingChatClient
    {
        public int CallCount { get; private set; }
        private readonly int _statusCode;

        public AlwaysFailingChatClient(IChatClient innerClient, int statusCode = 503) : base(innerClient)
        {
            _statusCode = statusCode;
        }

        public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
                                                              ChatOptions? options = null,
                                                              CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            CallCount++;

            //throw new TestServiceUnavailableException();

            throw new TestClientResultException(_statusCode);
        }
    }

    public sealed class TestClientResultException : ClientResultException
    {
        public TestClientResultException(int statusCode) : base($"Simulated HTTP {statusCode} for testing.")
        {
            Status = statusCode;
        }
    }

    //public sealed class TestServiceUnavailableException : ClientResultException
    //{
    //    public TestServiceUnavailableException()
    //        : base("Simulated service unavailable for testing.")
    //    {
    //        Status = 503;
    //    }
    //}
}
