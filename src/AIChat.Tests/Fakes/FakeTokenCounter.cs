using _01_AI_Chat.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIChat.Tests.Fakes
{
    public class FakeTokenCounter : ITokenCounter
    {
        public int CountTokens(string text) => 10;
    }
}
