using System;

namespace _01_AI_Chat.Services.Exceptions
{
    public sealed class TokenBudgetExceededException : Exception
    {
        public TokenBudgetExceededException(string message) : base(message)
        {
        }
    }
}
