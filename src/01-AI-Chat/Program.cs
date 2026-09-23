using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.AI;
using OpenAI;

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

Console.WriteLine("OpenAI API key loaded successfully.");

IChatClient chatClient = new OpenAIClient(apiKey)
                            .GetChatClient("gpt-5-mini")
                            .AsIChatClient();

Console.WriteLine("Ask the AI a question (type 'exit' to quit):");
string? prompt = Console.ReadLine();

if (string.IsNullOrWhiteSpace(prompt))
{
    Console.WriteLine("A prompt is required to ask the AI a question.");
    return;
}

ChatResponse response = await chatClient.GetResponseAsync(prompt);

Console.WriteLine();
Console.WriteLine("AI Response:");
Console.WriteLine(response.Text);
