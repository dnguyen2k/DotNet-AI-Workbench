using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text;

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


IChatClient chatClient = new OpenAIClient(apiKey)
                            .GetChatClient("gpt-5-mini")
                            .AsIChatClient();

List<ChatMessage> chatHistory = 
[
    new ChatMessage(
        ChatRole.System, 
        "You are a helpful assistant.")
];

Console.WriteLine("Ask the AI a question (type 'exit' to quit):");

while (true)
{
    Console.Write("You: ");
    string? prompt = Console.ReadLine();

    if(string.Equals(
        prompt, 
        "exit", 
        StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if(string.IsNullOrWhiteSpace(prompt))
    {
        continue;
    }

    chatHistory.Add(
        new ChatMessage(
            ChatRole.User,
            prompt));

    //ChatResponse response = 
    //    await chatClient.GetResponseAsync(chatHistory);

    //Console.WriteLine();
    //Console.WriteLine($"AI: {response.Text}");
    //Console.WriteLine();

    //chatHistory.Add(
    //    new ChatMessage(
    //        ChatRole.Assistant,
    //        response.Text));

    Console.WriteLine();
    Console.WriteLine("AI: ");

    StringBuilder responseBuilder = new();

    await foreach(ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(chatHistory))
    {
        if (update.Text is not null)
        {
            responseBuilder.Append(update.Text);
            Console.Write(update.Text);
        }
    }

    Console.WriteLine();
    Console.WriteLine();

    string completeResponse = responseBuilder.ToString();

    chatHistory.Add(
        new ChatMessage(
            ChatRole.Assistant,
            completeResponse));

}
