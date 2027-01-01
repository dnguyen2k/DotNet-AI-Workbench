using _01_AI_Chat.Services;
using Microsoft.Extensions.AI;
using Xunit;

namespace AIChat.Tests;

public class ConversationManagerTests
{
    [Fact]
    public void SetSystemPrompt_ReplacesExistingPrompt()
    {
        var manager = new ConversationManager();

        manager.SetSystemPrompt("First prompt");
        manager.SetSystemPrompt("Second prompt");

        var message = Assert.Single(manager.GetMessages());

        Assert.Equal(ChatRole.System, message.Role);
        Assert.Equal("Second prompt", message.Text);
    }

    [Fact]
    public void ClearConversationMessages_PreservesSystemPrompt()
    {
        var manager = new ConversationManager();

        manager.SetSystemPrompt("You are a C# developer.");

        manager.AddMessage(
            new ChatMessage(ChatRole.User, "Hello"));

        manager.AddMessage(
            new ChatMessage(ChatRole.Assistant, "Welcome"));

        manager.ClearConversationMessages();

        var message = Assert.Single(manager.GetMessages());

        Assert.Equal(ChatRole.System, message.Role);
        Assert.Equal("You are a C# developer.", message.Text);
    }

    [Fact]
    public void SetSystemPrompt_Null_RemovesOnlySystemPrompt()
    {
        var manager = new ConversationManager();

        manager.SetSystemPrompt("You are a C# developer.");

        manager.AddMessage(
            new ChatMessage(ChatRole.User, "Hello"));

        manager.SetSystemPrompt(null);

        var message = Assert.Single(manager.GetMessages());

        Assert.Equal(ChatRole.User, message.Role);
        Assert.Null(manager.GetSystemPrompt());
    }
}