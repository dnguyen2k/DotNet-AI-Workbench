using _01_AI_Chat.Models;
using _01_AI_Chat.Validators;
using Microsoft.Extensions.AI;

namespace _01_AI_Chat.Services
{
    public sealed class RecommendationService
    {
        private readonly IChatClient _chatClient;
        private readonly TechnologyRecommendationValidator _validator;

        public RecommendationService(IChatClient chatClient, TechnologyRecommendationValidator validator)
        {
            _chatClient = chatClient;
            _validator = validator;
        }

        public async Task<TechnologyRecommendation> GetTechnologyRecommendationAsync(CancellationToken cancellationToken)
        {
            string prompt =
                """
                Recommend an appropriate database technology for an enterprise .NET application the requires:

                    - Relational data
                    - ACID transactions
                    - High reliability
                    - Strong .NET integration

                    Provide a confidence value between 0 and 100.
                """;


            ChatResponse<TechnologyRecommendation> response = await _chatClient.GetResponseAsync<TechnologyRecommendation>(prompt,
                                                                                                                           options: null,
                                                                                                                           useJsonSchemaResponseFormat: false,
                                                                                                                           cancellationToken);

            TechnologyRecommendation recommendation =  response.Result;

            if (!_validator.IsValid(recommendation))
            {
                throw new InvalidOperationException(
                    //$"Invalid confidence value: {recommendation.Confidence}");
                    "AI recommendation failed validation: Technology must not be blank, " +
                                                    "and Confidence must be between 0 and 100.");
            }

            return recommendation;

        }
    }
}
