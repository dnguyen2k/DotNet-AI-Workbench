using _01_AI_Chat.Models;

namespace _01_AI_Chat.Validators
{
    public sealed class TechnologyRecommendationValidator
    {
        public bool IsValid(TechnologyRecommendation recommendation)
        {
            return recommendation.Confidence is >= 0 and <= 100;
        }
    }
}
