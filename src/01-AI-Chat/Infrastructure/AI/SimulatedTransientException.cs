using System;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Infrastructure.AI
{
    public sealed class SimulatedTransientException : Exception
    {
        public SimulatedTransientException(string message) : base(message) { }
    }
}
