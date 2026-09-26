using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.AI;
using OpenAI;
using _01_AI_Chat.Models;
using _01_AI_Chat.Services;
using Microsoft.Extensions.DependencyInjection;
using _01_AI_Chat.Validators;

IConfigurationRoot configuration =
    new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

string? apiKey = configuration["OpenAI:ApiKey"];

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("OpenAI API key was not found.");
    return;
}

ServiceCollection services = new();

IChatClient chatClient = new OpenAIClient(apiKey)
                            .GetChatClient("gpt-5-mini")
                            .AsIChatClient();

services.AddSingleton<IChatClient>(chatClient);

services.AddTransient<RecommendationService>();

services.AddTransient<TechnologyRecommendationValidator>();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

RecommendationService recommendationService = serviceProvider.GetRequiredService<RecommendationService>();

//TechnologyRecommendationValidator validator = serviceProvider.GetRequiredService<TechnologyRecommendationValidator>();

TechnologyRecommendation recommendation = await recommendationService.GetTechnologyRecommendationAsync();

Console.WriteLine();
Console.WriteLine("Structured Recommendation");
Console.WriteLine("-------------------------");
Console.WriteLine(
    $"Technology : {recommendation.Technology}");
Console.WriteLine(
    $"Reason     : {recommendation.Reason}");
Console.WriteLine(
    $"Confidence : {recommendation.Confidence}");
