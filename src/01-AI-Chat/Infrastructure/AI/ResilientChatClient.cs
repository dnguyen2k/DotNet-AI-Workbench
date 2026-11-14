using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using System.ClientModel;
using System.Diagnostics;

namespace _01_AI_Chat.Infrastructure.AI
{
    public sealed class ResilientChatClient : DelegatingChatClient
    {
        private readonly ResiliencePipeline _pipeline;
        private readonly ILogger<ResilientChatClient> _logger;

        public ResilientChatClient(IChatClient innerClient,  ILogger<ResilientChatClient> logger) : base(innerClient)
        {
            _logger = logger;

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
                        _logger.LogWarning(
                            args.Outcome.Exception,
                            "Retry {RetryNumber} scheduled after {RetryDelaySeconds:F2} seconds.",
                            args.AttemptNumber + 1,
                            args.RetryDelay.TotalSeconds);

                        return default;
                    }
                })
                .Build();
        }

        public override async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
                                                                        ChatOptions? options = null,
                                                                        CancellationToken cancellationToken = default)
        {
            string requestId = Guid.NewGuid().ToString("N");

            using IDisposable? scope = _logger.BeginScope("RequestId={RequestId}", requestId);

            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                ChatResponse response = await _pipeline.ExecuteAsync(
                                                            async token =>
                                                            {
                                                                return await base.GetResponseAsync(messages, options, token);
                                                            },
                                                            cancellationToken);

                stopwatch.Stop();

                _logger.LogInformation(
                    "AI request completed successfully in {ElapsedMilliseconds} ms.",
                    stopwatch.ElapsedMilliseconds);

                return response;
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "AI request canceled after {ElapsedMilliseconds} ms.",
                    stopwatch.ElapsedMilliseconds);

                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(
                    ex,
                    "AI request failed after {ElapsedMilliseconds} ms.",
                    stopwatch.ElapsedMilliseconds);

                throw;
            }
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
