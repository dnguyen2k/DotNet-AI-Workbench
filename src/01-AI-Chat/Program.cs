using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text;
using _01_AI_Chat.Models;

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

await RunStructureOutputExperiment(chatClient);

//List<ChatMessage> chatHistory = 
//[
//    new ChatMessage(
//        ChatRole.System, 
//        "You are a helpful assistant.")
//];

//Console.WriteLine("Ask the AI a question (type 'exit' to quit):");

//while (true)
//{
//    Console.Write("You: ");
//    string? prompt = Console.ReadLine();

//    if(string.Equals(
//        prompt, 
//        "exit", 
//        StringComparison.OrdinalIgnoreCase))
//    {
//        break;
//    }

//    if(string.IsNullOrWhiteSpace(prompt))
//    {
//        continue;
//    }

//    chatHistory.Add(
//        new ChatMessage(
//            ChatRole.User,
//            prompt));


//    Console.WriteLine();
//    Console.WriteLine("AI: ");

//    StringBuilder responseBuilder = new();

//    await foreach(ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(chatHistory))
//    {
//        if (update.Text is not null)
//        {
//            responseBuilder.Append(update.Text);
//            Console.Write(update.Text);
//        }
//    }

//    Console.WriteLine();
//    Console.WriteLine();

//    string completeResponse = responseBuilder.ToString();

//    chatHistory.Add(
//        new ChatMessage(
//            ChatRole.Assistant,
//            completeResponse));

//}

static async Task RunStructureOutputExperiment(IChatClient chatClient)
{
    string prompt =
        """
        Recommend an appropriate database technology for an enterprise .NET application that requires:

            - Relational data
            - ACID transactions
            - High reliability
            - Strong .NET integration

        Provide a confidence value between 0 and 100 for your recommendation.
        """;

    ChatResponse<TechnologyRecommendation> response =
        await chatClient.GetResponseAsync<TechnologyRecommendation>(
            prompt);

    TechnologyRecommendation recommendation = response.Result;

    Console.WriteLine();
    Console.WriteLine(
        $"Runtime Type: {recommendation.GetType().Name}");

    Console.WriteLine($"recommendation.Confidence: {recommendation.Confidence}");

    if (!TechnologyRecommendation.IsValid(recommendation))
    {
        Console.WriteLine(
            $"Invalid confidence value: {recommendation.Confidence}");

        return;
    }

    //if (recommendation.Confidence is < 0 or > 100)
    //{
    //    Console.WriteLine(
    //        $"Invalid confidence value: {recommendation.Confidence}");

    //    return;
    //}

    if (recommendation.Confidence >= 80)
    {
        Console.WriteLine(
            "Application Decision: High-confidence recommendation.");
    }
    else
    {
        Console.WriteLine(
            "Application Decision: Recommendation requires review.");
    }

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
