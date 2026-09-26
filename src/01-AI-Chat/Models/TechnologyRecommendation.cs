using System;
using System.Collections.Generic;
using System.Text;

namespace _01_AI_Chat.Models
{
    public sealed class TechnologyRecommendation
    {
        public required string Technology { get; init; }

        public required string Reason { get; init; }

        public int Confidence { get; init; }

    }
}
