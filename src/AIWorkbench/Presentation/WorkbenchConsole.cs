using System.Diagnostics;
using _01_AI_Chat.Services;
using _01_AI_Chat.Interfaces;
using Spectre.Console;
using Microsoft.Extensions.AI;

namespace AIWorkbench.Presentation;

public sealed class WorkbenchConsole
{
    private readonly AIConversationService _conversationService;
    private readonly bool _useFakeClient;
    private readonly ConversationManager _conversationManager = new();
    private readonly ITokenCounter _tokenCounter = new TokenCounter();

    public WorkbenchConsole(AIConversationService conversationService, ConversationManager conversationManager, ITokenCounter tokenCounter, bool useFakeClient)
    {
        _conversationService = conversationService;
        _conversationManager = conversationManager;
        _tokenCounter = tokenCounter;
        _useFakeClient = useFakeClient;
    }

    public async Task RunAsync()
    {
        DisplayHeader();

        while (true)
        {
            AnsiConsole.WriteLine();

            string selection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]What would you like to do?[/]")
                    .AddChoices(
                        "Interactive AI Chat",
                        "Conversation History",
                        "Clear Conversation",
                        "System Prompt Configuration",
                        "Token Usage & Statistics",
                        "Exit"));

            switch (selection)
            {
                case "Interactive AI Chat":
                    await RunChatAsync();
                    break;

                case "Conversation History":
                    DisplayConversationHistory();
                    break;

                case "Clear Conversation":
                    ClearConversation();
                    break;

                case "System Prompt Configuration":
                    ConfigureSystemPrompt();
                    break;

                case "Token Usage & Statistics":
                    DisplayTokenStatistics();
                    break;

                case "Exit":
                    AnsiConsole.MarkupLine(
                        "[green]Thank you for using AI Workbench![/]");

                    return;
            }
        }
    }

    private void DisplayHeader()
    {
        AnsiConsole.Write(new FigletText("AI Workbench").Color(Color.Cyan));

        AnsiConsole.MarkupLine("[grey]Interactive AI Development Platform[/]");

        AnsiConsole.Write(new Rule().RuleStyle("grey"));

        string mode = _useFakeClient
                            ? "[yellow]Demo Mode[/]"
                            : "[green]Live AI Mode[/]";

        AnsiConsole.MarkupLine($"Operating Mode: {mode}");
        AnsiConsole.WriteLine();
    }

    private async Task RunChatAsync()
    {
        AnsiConsole.Write(new Rule("[cyan]Interactive AI Chat[/]"));

        AnsiConsole.MarkupLine("[grey]Type 'exit' to return to the main menu.[/]");

        while (true)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Markup("[green]You:[/] ");

            string? input = Console.ReadLine();

            if (input is null || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            try
            {
                AnsiConsole.Markup("[cyan]AI:[/] ");

                Stopwatch stopwatch = Stopwatch.StartNew();

                long? timeToFirstFragment = null;
                int fragmentCount = 0;

                await foreach (string fragment in _conversationService.SendMessageStreamingAsync(input))
                {
                    if (string.IsNullOrEmpty(fragment))
                    {
                        continue;
                    }

                    timeToFirstFragment ??= stopwatch.ElapsedMilliseconds;

                    fragmentCount++;

                    Console.Write(fragment);
                }

                stopwatch.Stop();

                Console.WriteLine();
                Console.WriteLine();

                DisplayResponseMetrics(timeToFirstFragment, stopwatch.ElapsedMilliseconds, fragmentCount);
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error: {Markup.Escape(ex.Message)}[/]");
            }
        }
    }


    private static void DisplayResponseMetrics(long? timeToFirstFragment, long totalDuration, int fragmentCount)
    {
        var table = new Table()
                            .Border(TableBorder.Rounded)
                            .Title("[cyan]Response Metrics[/]");

        table.AddColumn("Metric");
        table.AddColumn("Value");

        table.AddRow("Time to first fragment", timeToFirstFragment.HasValue ? $"{timeToFirstFragment.Value:N0} ms" : "N/A");

        table.AddRow("Total duration", $"{totalDuration:N0} ms");

        table.AddRow("Fragments received", fragmentCount.ToString("N0"));

        AnsiConsole.Write(table);
    }

    private void DisplayConversationHistory()
    {
        AnsiConsole.Write(new Rule("[cyan]Conversation History[/]"));

        var messages = _conversationManager.GetMessages();

        if (messages.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No conversation history available.[/]");

            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[cyan]Conversation History[/]");

        table.AddColumn("#");
        table.AddColumn("Role");
        table.AddColumn("Message");

        for (int index = 0; index < messages.Count; index++)
        {
            ChatMessage message = messages[index];

            string role = message.Role.ToString();

            string color = message.Role == ChatRole.User
                                                    ? "green"
                                                    : message.Role == ChatRole.Assistant
                                                        ? "cyan"
                                                        : "grey";

            table.AddRow(
                    (index + 1).ToString(),
                    $"[{color}]{Markup.Escape(role)}[/]",
                    Markup.Escape(message.Text ?? string.Empty));
        }

        AnsiConsole.Write(table);

        AnsiConsole.MarkupLine($"[grey]Total messages: {messages.Count}[/]");
    }

    private void ClearConversation()
    {
        if (!_conversationManager.GetMessages().Any(m => m.Role != ChatRole.System))
        {
            AnsiConsole.MarkupLine("[yellow]There is no conversation history to clear.[/]");

            return;
        }

        bool confirmed = AnsiConsole.Confirm("Are you sure you want to clear the conversation?", false);

        if (!confirmed)
        {
            AnsiConsole.MarkupLine("[grey]Operation cancelled.[/]");

            return;
        }

        _conversationManager.ClearConversationMessages();

        AnsiConsole.MarkupLine("[green]Conversation history cleared successfully.[/]");
    }

    private void ConfigureSystemPrompt()
    {
        AnsiConsole.Write(new Rule("[cyan]System Prompt Configuration[/]"));

        string? currentPrompt =  _conversationManager.GetSystemPrompt();

        AnsiConsole.MarkupLine($"Current prompt: [yellow]{Markup.Escape(currentPrompt ?? "Not configured")}[/]");

        AnsiConsole.MarkupLine(
                            "[grey]Enter a new system prompt, " +
                            "'/clear' to remove it, " +
                            "or press Enter to keep it unchanged.[/]");

        AnsiConsole.Markup("[green]System Prompt:[/] ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            return;
        }

        if (input.Trim().Equals("/clear", StringComparison.OrdinalIgnoreCase))
        {
            _conversationManager.SetSystemPrompt(null);

            AnsiConsole.MarkupLine("[green]System prompt removed.[/]");

            return;
        }

        _conversationManager.SetSystemPrompt(input);

        AnsiConsole.MarkupLine("[green]System prompt updated successfully.[/]");
    }

    private void DisplayTokenStatistics()
    {
        AnsiConsole.Write(new Rule("[cyan]Token Usage & Statistics[/]"));

        var messages = _conversationManager.GetMessages();

        var table = new Table().Border(TableBorder.Rounded);

        table.AddColumn("Role");
        table.AddColumn("Messages");
        table.AddColumn("Estimated Tokens");

        long totalTokens = 0;

        var messageGroups = messages.GroupBy(m => m.Role);

        foreach (var group in messageGroups)
        {
            long roleTokens = group.Sum(m => (long)_tokenCounter.CountTokens(m.Text ?? string.Empty));

            totalTokens += roleTokens;

            table.AddRow(
                    Markup.Escape(group.Key.ToString()),
                    group.Count().ToString("N0"),
                    roleTokens.ToString("N0"));
        }

        table.AddRow(
            "[yellow]Total[/]",
            messages.Count.ToString("N0"),
            totalTokens.ToString("N0"));

        AnsiConsole.Write(table);

        AnsiConsole.MarkupLine("[grey]Estimated tokens in stored conversation history.[/]");
    }

    public static bool? SelectOperatingMode(string? apiKey)
    {
        while (true)
        {
            string selection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Select an operating mode:[/]")
                    .AddChoices(
                        "Demo Mode (No API key required)",
                        "Live AI Mode (OpenAI)",
                        "Exit"));

            switch (selection)
            {
                case "Demo Mode (No API key required)":
                    return true;

                case "Live AI Mode (OpenAI)":

                    if (string.IsNullOrWhiteSpace(apiKey))
                    {
                        AnsiConsole.MarkupLine(
                            "[red]OpenAI API key is not configured.[/]");

                        continue;
                    }

                    bool confirmed = AnsiConsole.Confirm(
                        "Live AI sends messages to OpenAI " +
                        "and may incur API charges. Continue?",
                        false);

                    if (confirmed)
                    {
                        return false;
                    }

                    break;

                case "Exit":
                    return null;
            }
        }
    }
}