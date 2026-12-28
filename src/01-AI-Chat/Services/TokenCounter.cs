using _01_AI_Chat.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Services
{
    public class TokenCounter : ITokenCounter
    {
        public int CountTokens(string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            if (text.Length == 0)
                return 0;

            // Approximate token count: 1 token per 4 characters.
            return (int)Math.Ceiling(text.Length / 4.0);
        }
    }
}
