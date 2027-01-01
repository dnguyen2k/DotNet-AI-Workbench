using _01_AI_Chat.Infrastructure.AI;
using _01_AI_Chat.Interfaces;
using _01_AI_Chat.Services;
using AIWorkbench.Infrastructure;
using AIWorkbench.Presentation;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenAI;


//IConfigurationRoot configuration = new ConfigurationBuilder()
//                                                    .AddUserSecrets<Program>()
//                                                    .Build();

IConfigurationRoot configuration = new ConfigurationBuilder()
                                                .AddJsonFile("appsettings.json", optional: false)
                                                .AddUserSecrets<Program>()
                                                .Build();

//string apiKey = configuration["OpenAI:ApiKey"]
//                                    ?? throw new InvalidOperationException(
//                                        "OpenAI API key is not configured.");

//bool useFakeClient = configuration.GetValue<bool>("AI:UseFakeClient");

//string? apiKey = configuration["OpenAI:ApiKey"];

string? apiKey = configuration["OpenAI:ApiKey"];

bool? selectedMode = WorkbenchConsole.SelectOperatingMode(apiKey);

if (selectedMode is null)
{
    return;
}

bool useFakeClient = selectedMode.Value;

if (!useFakeClient && string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "OpenAI API key is not configured.");
}

ServiceCollection services = new();

services.AddLogging(logging =>
{
    logging.AddSimpleConsole(options =>
    {
        options.IncludeScopes = true;
    });

    logging.SetMinimumLevel(LogLevel.Information);
});

//services.AddSingleton<IChatClient>(serviceProvider =>
//{
//    IChatClient openAIChatClient = new OpenAIClient(apiKey)
//                                                .GetChatClient("gpt-5-mini")
//                                                .AsIChatClient();

//    ILogger<ResilientChatClient> logger =
//        serviceProvider.GetRequiredService<ILogger<ResilientChatClient>>();

//    return new ResilientChatClient(openAIChatClient, logger);
//});

services.AddSingleton<IChatClient>(serviceProvider =>
{
    if (useFakeClient)
    {
        return new DevelopmentFakeChatClient();
    }

    IChatClient openAIChatClient = new OpenAIClient(apiKey!)
                                                .GetChatClient("gpt-5-mini")
                                                .AsIChatClient();

    ILogger<ResilientChatClient> logger =
        serviceProvider.GetRequiredService<ILogger<ResilientChatClient>>();

    return new ResilientChatClient(openAIChatClient, logger);
});

services.AddSingleton<ITokenCounter, TokenCounter>();
services.AddSingleton<ConversationManager>();
services.AddSingleton<ConversationContextManager>();
services.AddSingleton<AIConversationService>();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

var conversationService = serviceProvider.GetRequiredService<AIConversationService>();

var conversationManager = serviceProvider.GetRequiredService<ConversationManager>();

var tokenCounter = serviceProvider.GetRequiredService<ITokenCounter>();

var workbenchConsole = new WorkbenchConsole(conversationService, conversationManager, tokenCounter, useFakeClient);

await workbenchConsole.RunAsync();

//Console.WriteLine("AIWorkbench services initialized successfully!");

//Console.WriteLine();
//Console.WriteLine("AIWorkbench - Interactive Chat");
//Console.WriteLine("Type 'exit' to quit.");
//Console.WriteLine();

//while (true)
//{
//    Console.Write("You: ");

//    string? input = Console.ReadLine();

//    if (input is null ||
//        input.Equals("exit", StringComparison.OrdinalIgnoreCase))
//    {
//        break;
//    }

//    if (string.IsNullOrWhiteSpace(input))
//    {
//        continue;
//    }

//    try
//    {
//        Console.WriteLine();
//        Console.Write("AI: ");

//        await foreach (string fragment in
//            conversationService.SendMessageStreamingAsync(input))
//        {
//            Console.Write(fragment);
//        }

//        Console.WriteLine();
//        Console.WriteLine();

//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Error: {ex.Message}");
//    }
//}

//Console.WriteLine("AIWorkbench closed.");
