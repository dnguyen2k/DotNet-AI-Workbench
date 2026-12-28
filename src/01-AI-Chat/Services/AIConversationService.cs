using _01_AI_Chat.Interfaces;
using _01_AI_Chat.Services.Exceptions;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace _01_AI_Chat.Services
{
    public sealed class AIConversationService
    {

        private readonly IChatClient _chatClient;
        private readonly ConversationManager _conversationManager;
        private readonly ConversationContextManager _contextManager;
        private readonly ITokenCounter _tokenCounter;

        public AIConversationService(IChatClient chatClient, ConversationManager conversationManager, ConversationContextManager contextManager, ITokenCounter tokenCounter)
        {
            _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));
            _conversationManager = conversationManager ?? throw new ArgumentNullException(nameof(conversationManager));
            _contextManager = contextManager ?? throw new ArgumentNullException(nameof(contextManager));
            _tokenCounter = tokenCounter ?? throw new ArgumentNullException(nameof(tokenCounter));
        }

        public async Task<string> SendMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            var messages = PrepareMessages(userMessage);

            // Send the request. Polly handles transient retries
            // through our existing ResilientChatClient.
            var response = await _chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

            // Save the exchange only after the API succeeds.
            _conversationManager.AddExchange(new ChatMessage(ChatRole.User, userMessage), response.Messages);

            return response.Text;
        }

        public async IAsyncEnumerable<string> SendMessageStreamingAsync(string userMessage, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var messages = PrepareMessages(userMessage);

            var updates = new List<ChatResponseUpdate>();

            // Stream the response and collect updates for reconstruction.
            // Streaming retry behavior must be handled separately.
            await foreach (var update in _chatClient.GetStreamingResponseAsync(messages, cancellationToken: cancellationToken))
            {
                updates.Add(update);

                if(!string.IsNullOrEmpty(update.Text))
                {
                    yield return update.Text;
                }
            }

            ChatResponse completeResponse = updates.ToChatResponse();

            // Save the exchange only after the stream completes successfully
            _conversationManager.AddExchange(new ChatMessage(ChatRole.User, userMessage), completeResponse.Messages);

        }


        private List<ChatMessage> PrepareMessages(string userMessage)
        {
            // Move the existing preparation logic here.
            ArgumentException.ThrowIfNullOrWhiteSpace(userMessage);

            const int maxInputTokens = 1000; // Example token limit for the model.

            int questionTokens = _tokenCounter.CountTokens(userMessage);

            if (questionTokens < 0)
            {
                throw new ArgumentException(
                    "Token counter returned a negative token count.",
                    nameof(userMessage));
            }

            if (questionTokens > maxInputTokens)
            {
                throw new ArgumentException(
                    $"User message exceeds the maximum token limit of {maxInputTokens}.",
                    nameof(userMessage));
            }

            int remainingTokens = maxInputTokens - questionTokens;

            // Select history only if we have tokens remaining.
            var history = _conversationManager.GetMessages();
            IReadOnlyList<ChatMessage> selectedHistory;

            if (remainingTokens == 0)
            {
                if (history.Any(msg => msg.Role == ChatRole.System))
                {
                    throw new TokenBudgetExceededException(
                        "Insufficient token budget for required system messages.");
                }

                selectedHistory = Array.Empty<ChatMessage>();
            }
            else
            {
                selectedHistory =
                    _contextManager.SelectMessagesWithinTokenBudget(
                        history,
                        remainingTokens);
            }

            // Create a temporary request containing selected history.
            var messages = selectedHistory.ToList();

            // Always include the current user message.
            messages.Add(new ChatMessage(ChatRole.User, userMessage));

            // Return the prepared messages.
            return messages;
        }
    }
}
