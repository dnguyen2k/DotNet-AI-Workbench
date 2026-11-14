### Day 1 - Conversation history -- Understand how AI remembers earlier messages

## --- First Client Message Flow --#
![alt text](image.png)

## -- First example -- ##
var messages = new List<ChatMessage>
{
    new(ChatRole.User,
        "My favorite language is C#."),

    new(ChatRole.Assistant,
        "C# is an excellent language."),

    new(ChatRole.User,
        "What is my favorite language?")
};

var response = await chatClient.GetResponseAsync(messages);

## -- Second example -- ##

var messages = new List<ChatMessage>();

messages.Add(
    new ChatMessage(
        ChatRole.User,
        "My favorite language is C#."
    )
);

var response1 =
    await chatClient.GetResponseAsync(messages);

// Save the assistant's response.
messages.AddMessages(response1);

messages.Add(
    new ChatMessage(
        ChatRole.User,
        "What is my favorite language?"
    )
);

var response2 =
    await chatClient.GetResponseAsync(messages);

// Save the second assistant response.
messages.AddMessages(response2);


## --- Second Client Message Flow --- ##
![alt text](image-1.png)

## --- Single Responsibility Principle (SRP) --- ##
![alt text](image-2.png)



## -- Day 3 -- ##


 === AIConversationService.SendMessageAsync() workflow ===

![alt text](image-3.png)

![alt text](image-5.png)

![alt text](image-6.png)

if (selectedMessages.Count == 0)
{
    throw new InvalidOperationException(
        "Your message exceeds the available token budget.");
}

## -- Memory cue -- ##
Prepare → Validate → Execute → Commit

Failure before commit → History unchanged