using _01_AI_Chat.Interfaces;

namespace AIChat.Tests.Fakes;

public class ConfigurableFakeTokenCounter : ITokenCounter
{
    private readonly Dictionary<string, int> _tokenCounts;

    public ConfigurableFakeTokenCounter(Dictionary<string, int> tokenCounts)
    {
        _tokenCounts = tokenCounts
            ?? throw new ArgumentNullException(nameof(tokenCounts));
    }

    public int CountTokens(string text)
    {
        if (!_tokenCounts.TryGetValue(text, out int tokens))
        {
            throw new KeyNotFoundException(
                $"No token count configured for message: {text}");
        }

        return tokens;
    }
}