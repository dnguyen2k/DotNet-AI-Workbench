using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.AI;

namespace _01_AI_Chat.Services
{
    public sealed class ConversationManager
    {
        private readonly List<ChatMessage> _messages = new();

        public void AddExchange(ChatMessage userMessage, IEnumerable<ChatMessage> assistantMessages)
        {
            // Step 1: Validate inputs.
            ArgumentNullException.ThrowIfNull(userMessage);
            ArgumentNullException.ThrowIfNull(assistantMessages);

            // Materialize the enumerable once.
            var assistantList = assistantMessages.ToList();

            // Validate individual messages.
            if (assistantList.Any(message => message is null))
            {
                throw new ArgumentException(
                    "Assistant messages cannot contain null values.",
                    nameof(assistantMessages));
            }

            // Step 2: Prepare the complete exchange.
            var exchange = new List<ChatMessage> { userMessage };
            exchange.AddRange(assistantList);

            // Step 3: Commit the exchange.
            _messages.AddRange(exchange);
        }

        public void AddMessage(ChatMessage message)
        {
            _messages.Add(message ?? throw new ArgumentNullException(nameof(message)));
        }

        public IReadOnlyList<ChatMessage> GetMessages()
        {
            return _messages.ToList().AsReadOnly();
        }

        public void ClearHistory()
        {
            _messages.Clear();
        }

        public string? GetSystemPrompt()
        {
            return _messages.FirstOrDefault(m => m.Role == ChatRole.System)?.Text;
        }

        public void SetSystemPrompt(string? prompt)
        {
            _messages.RemoveAll(m => m.Role == ChatRole.System);

            if (!string.IsNullOrWhiteSpace(prompt))
            {
                _messages.Insert(0, new ChatMessage(ChatRole.System, prompt.Trim()));
            }
        }

        public void ClearConversationMessages()
        {
            _messages.RemoveAll(m => m.Role != ChatRole.System);
        }
    }
}
