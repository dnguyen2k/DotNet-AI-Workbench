using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;

namespace _01_AI_Chat.Infrastructure.AI
{
    public sealed class FailingStreamingChatClient : DelegatingChatClient
    {
        public FailingStreamingChatClient(IChatClient innerClient) : base(innerClient)
        {
        }
        public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
                                                                                       ChatOptions? options = null,
                                                                                       [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            string[] fakeResponses =
            {
                "Hello",
                " "
            };

            foreach (var response in fakeResponses)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await Task.Yield();

                yield return new ChatResponseUpdate(
                    ChatRole.Assistant,
                    response);
            }

            throw new FakeServiceUnavailableException();
        }
    }
}
