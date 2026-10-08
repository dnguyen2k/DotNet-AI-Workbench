using Microsoft.Extensions.AI;
using Polly;
using Polly.Retry;
using System.ClientModel;

namespace _01_AI_Chat.Infrastructure.AI
{
    public sealed class ResilientChatClient : DelegatingChatClient
    {
        private readonly ResiliencePipeline _pipeline;

        public ResilientChatClient(IChatClient innerClient) : base(innerClient) 
        {
            _pipeline = new ResiliencePipelineBuilder()
                .AddRetry(new RetryStrategyOptions
                {
                    ShouldHandle = new PredicateBuilder()
                        .Handle<ClientResultException>(ex => IsTransient(ex)),

                    MaxRetryAttempts = 2,
                    Delay = TimeSpan.FromSeconds(1),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,

                    OnRetry = args =>
                    {
                        Console.WriteLine(
                            $"Retry attempt {args.AttemptNumber + 1} " +
                            $"after {args.RetryDelay.TotalSeconds:F2} seconds.");

                        return default;
                    }
                })
                .Build();
        }

        public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, 
                                                                        ChatOptions? options = null, 
                                                                        CancellationToken cancellationToken = default)
        {
            return _pipeline.ExecuteAsync(
                async token  =>
                {
                    return await base.GetResponseAsync(messages, 
                                                        options, 
                                                        token);  // ← Polly callback token
                }, 
                cancellationToken).AsTask();   // ← caller's token
        }

        private static bool IsTransient(ClientResultException exception)
        {
            return exception.Status == 429 ||
                   exception.Status == 500 ||
                   exception.Status == 502 ||
                   exception.Status == 503 ||
                   exception.Status == 504;
        }


    }
}
