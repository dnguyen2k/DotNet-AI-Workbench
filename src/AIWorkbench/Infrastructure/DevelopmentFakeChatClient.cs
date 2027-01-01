using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;

namespace AIWorkbench.Infrastructure;

public sealed class DevelopmentFakeChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
                                                    ChatOptions? options = null,
                                                    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        string response = GenerateResponse(messages);

        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant,response)));
    }

    public async IAsyncEnumerable<ChatResponseUpdate>GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
                                                                                ChatOptions? options = null,
                                                                                [EnumeratorCancellation]
                                                                                CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        string response = GenerateResponse(messages);

        const int fragmentSize = 24;

        for (int offset = 0; offset < response.Length; offset += fragmentSize)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int length = Math.Min(fragmentSize,response.Length - offset);

            string fragment = response.Substring(offset,length);

            await Task.Delay(100, cancellationToken);

            yield return new ChatResponseUpdate(ChatRole.Assistant, fragment);
        }
    }

    private static string GenerateResponse(IEnumerable<ChatMessage> messages)
    {
        string input = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;

        input = input.Trim().TrimEnd('?', '.', '!').ToLowerInvariant();

        return input switch
        {
            "hello" or "hi" or "hey" =>
                "Hello! Welcome to AI Workbench. " +
                "How can I help you today?",

            "how are you" =>
                "I'm operating normally in Demo Mode. " +
                "Let's explore some software engineering concepts!",

            "bye" or "goodbye" or "good bye" =>
                "Goodbye! Thank you for exploring AI Workbench.",

            "help" or "what can you do" =>
                "In Demo Mode, I can demonstrate responses " +
                "about dependency injection, REST APIs, SQL Server, " +
                "C#, unit testing, and Agentic AI.",

            _ when input.Contains("dependency injection") =>
                "Dependency injection is a design pattern that " +
                "provides an object's dependencies externally. " +
                "It promotes loose coupling, maintainability, " +
                "and testability.",

            _ when input.Contains("rest api") ||
                   input.Contains("restful") =>
                "A REST API exposes resources through HTTP. " +
                "Common methods include GET, POST, PUT, " +
                "PATCH, and DELETE.",

            _ when input.Contains("sql") =>
                "SQL performance optimization involves examining " +
                "execution plans, selecting appropriate indexes, " +
                "maintaining statistics, and writing efficient queries.",

            _ when input.Contains("c#") =>
                "C# is a strongly typed, general-purpose programming " +
                "language used with .NET to build web, desktop, " +
                "cloud, and AI applications.",

            _ when input.Contains("unit test") ||
                   input.Contains("xunit") =>
                "Unit testing verifies individual components in " +
                "isolation. Frameworks such as xUnit help automate " +
                "regression testing and increase confidence in code changes.",

            _ when input.Contains("agentic ai") =>
                "Agentic AI describes systems that use AI models, " +
                "tools, context, and orchestration to pursue goals " +
                "and perform multi-step tasks.",

            _ =>
                "I am currently operating in Demo Mode with " +
                "predefined responses. Try asking about C#, SQL Server, " +
                "REST APIs, dependency injection, or Agentic AI."
        };
    }

    public object? GetService(Type serviceType,object? serviceKey = null)
    {
        return null;
    }

    public void Dispose()
    {
    }
}