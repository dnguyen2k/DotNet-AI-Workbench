using _01_AI_Chat.Interfaces;
using _01_AI_Chat.Services.Exceptions;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Services
{
    public class ConversationContextManager
    {
        private readonly ITokenCounter _tokenCounter;

        public ConversationContextManager(ITokenCounter tokenCounter)
        {
            _tokenCounter = tokenCounter ?? throw new ArgumentNullException(nameof(tokenCounter));
        }

        public IReadOnlyList<ChatMessage> SelectRecentMessages(IReadOnlyList<ChatMessage> history, int maxMessages)
        {
            ArgumentNullException.ThrowIfNull(history);

            if (maxMessages <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxMessages));
            }

            return history
                .TakeLast(maxMessages)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<ChatMessage> SelectMessagesWithinTokenBudget(IReadOnlyList<ChatMessage> history, int maxTokens)
        {
            ArgumentNullException.ThrowIfNull(history);

            if (maxTokens <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxTokens));


            // STEP 1: Collect system messages in their original order.
            var systemMessages = history
                .Where(msg => msg.Role == ChatRole.System)
                .ToList();

            var selectedMessages = new List<ChatMessage>();
            int totalTokens = 0;
            // STEP 2: Reserve tokens for system messages first.
            foreach (var message in systemMessages)
            {
                int messageTokens = _tokenCounter.CountTokens(message.Text);

                if (messageTokens < 0)
                {
                    throw new InvalidOperationException(
                        "Token counter returned a negative token count.");
                }

                // Check remaining capacity without integer overflow.
                if (messageTokens > maxTokens - totalTokens)
                {
                    throw new TokenBudgetExceededException(
                        "Required system messages exceed the available token budget.");
                }

                totalTokens += messageTokens;
            }


            // STEP 3: Select recent conversation messages.
            foreach (var message in history.Reverse())
            {
                // System messages have already been counted.
                if (message.Role == ChatRole.System)
                    continue;

                int messageTokens = _tokenCounter.CountTokens(message.Text);

                if (messageTokens < 0)
                {
                    throw new InvalidOperationException(
                        "Token counter returned a negative token count.");
                }

                // If a message doesn't fit, stop selecting older history.
                if (messageTokens > maxTokens - totalTokens)
                {
                    //// The newest non-system message must not be
                    //// silently dropped.
                    //if (selectedMessages.Count == 0)
                    //{
                    //    throw new TokenBudgetExceededException(
                    //        "The latest conversation message exceeds the available token budget.");
                    //}

                    // Optional history cannot fit.
                    // Stop selecting older messages.
                    break;
                }

                selectedMessages.Add(message);
                totalTokens += messageTokens;
            }

            // STEP 4: Restore chronological order.
            selectedMessages.Reverse();

            // STEP 5: Combine system messages with selected history.
            var combinedMessages = systemMessages
                .Concat(selectedMessages)
                .ToList();

            return combinedMessages.AsReadOnly();
        }
    }
}
