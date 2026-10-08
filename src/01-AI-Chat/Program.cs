using _01_AI_Chat.Infrastructure.AI;
using _01_AI_Chat.Models;
using _01_AI_Chat.Services;
using _01_AI_Chat.Validators;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using System.ClientModel;

IConfigurationRoot configuration = new ConfigurationBuilder()
                                    .AddUserSecrets<Program>()
                                    .Build();

string? apiKey = configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException("OpenAI API key is not configured.");

//if (string.IsNullOrWhiteSpace(apiKey))
//{
//    Console.WriteLine("OpenAI API key was not found.");
//    return;
//}

ServiceCollection services = new();

//IChatClient openAIChatClient = new OpenAIClient("This Is The Fake API Key For Testing")
//                            .GetChatClient("gpt-5-mini")
//                            .AsIChatClient();

IChatClient openAIChatClient = new OpenAIClient(apiKey)
                            .GetChatClient("gpt-5-mini")
                            .AsIChatClient();


IChatClient chatClient = new ChatClientBuilder(openAIChatClient)
                            .Use(innerClient => new ResilientChatClient(innerClient))
                            .Build();

var builder = new ChatClientBuilder(chatClient);

services.AddSingleton<IChatClient>(chatClient);

services.AddTransient<RecommendationService>();

services.AddTransient<TechnologyRecommendationValidator>();


using ServiceProvider serviceProvider = services.BuildServiceProvider();

RecommendationService recommendationService = serviceProvider.GetRequiredService<RecommendationService>();

using CancellationTokenSource userCancellationSource = new();
//userCancellationSource.CancelAfter(TimeSpan.FromSeconds(1));

using CancellationTokenSource timeoutSource = new();
timeoutSource.CancelAfter(TimeSpan.FromSeconds(30));

using CancellationTokenSource linkedSource = CancellationTokenSource.CreateLinkedTokenSource(userCancellationSource.Token, timeoutSource.Token);

//_ = Task.Run(async () =>
//{
//    await Task.Delay(TimeSpan.FromSeconds(1));
//    userCancellationSource.Cancel();
//});

try
{
    TechnologyRecommendation recommendation = await recommendationService.GetTechnologyRecommendationAsync(linkedSource.Token);


    Console.WriteLine();
    Console.WriteLine("Structured Recommendation");
    Console.WriteLine("-------------------------");
    Console.WriteLine(
        $"Technology : {recommendation.Technology}");
    Console.WriteLine(
        $"Reason     : {recommendation.Reason}");
    Console.WriteLine(
        $"Confidence : {recommendation.Confidence}");
}
catch (OperationCanceledException)
{
    if (userCancellationSource.IsCancellationRequested)
    {
        Console.WriteLine("The request was canceled by the user.");
    }
    else if (timeoutSource.IsCancellationRequested)
    {
        Console.WriteLine("The AI request timed out.");
    }
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine("=== PROVIDER FAILURE ===");
    Console.WriteLine($"Type: {ex.GetType().FullName}");
    Console.WriteLine($"Message: {ex.Message}");

    if (ex.InnerException is not null)
    {
        Console.WriteLine($"Inner Type: {ex.InnerException.GetType().FullName}");
        Console.WriteLine($"Inner Message: {ex.InnerException.Message}");
    }
}
