using System;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Interfaces
{
    public interface ITokenCounter
    {
        int CountTokens(string text);
    }
}
