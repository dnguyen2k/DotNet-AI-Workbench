### Day 1 - LLM fundamentals 
    *** Understand the AI concepts ***

1. LLM (Large Language Model) is a type of artificial intelligence model design to process, understand, and generate human-like text. LLMs are built using dep learning architectures, most notably the Transformer architecture.  When training an LLM, the training text is broken down into tokens by the tokenization process.  After the text has been broken down into tokens, a contextual vector, known as embedding, is assigned to each token.  These embedding vectors are multi-valued numeric data where each element of a token's vector represents a sementic attribute of the token.  The elements of a token's vector are determined based on how commonly tokens are used together or in similar contexts.  The goal is to predict the next token in the sequence based on the preceding tokens.  The model assigns a weight to each token in the existing sequence, representing its relative influence on the next token. The model then selects the most probable token to continue the sequence based on the predicted vector.  The process continues iteratively for each tokenin the sequence, with the output sequence being used regressively as the input for the next iteration.

2. Tokens are representation of units which input text is being broken down by LLM process called tokenization.  These units are words, character sets, or combination of words and punctuation. Each token is a unit of text that a language model processes.  A tokenizer converts text into tokens and maps those tokens to numerical IDs from the model's vocabulary.

3. Context window refers to the maximum amount of text, which measures in tokens, that a model can process, read, or consider at a single time when generating a response.

4. Prompt/messages are the structured inputs sent to a LLM to guide its output. A prompt is the specific instruction, text, or query provided to an AI model to elicit a response. It serves as the trigger and context for model's generation process. A message is an individual block of text assigned a specific role within a multiple-turn conversation sequence.  Instead of sending a single block of raw text, interactions are structured as an array of structured message objects.

5. System message is a foundational directive set at the top level of a model's context window to the define its identity, behavior, rules, and operational boundaries.

6. Temperature is a hyperparameter that controls the randomness, creativity, and predictability of a model's generated text.  It works by adjusting the probability distribution over the model's vocabulary when selecting the next token.

7. Embedding is a numerical representation of data -- such as text, image, audio, or code -- expressed as a dense vector of real number, i.e. [0.024, -0.158, 0.892, ...].  In natural language processing and machine learning, embeddings translate complex discrete inputs into a continuous multi-dimensional mathematical space where semantic meaning maps directly to geometric distance.  Words, phrases, or concepts with similar meaning sit close together in vector space, while unrelated concepts sit far apart.

8. RAG (Retrieval-Augmented Generation) is an AI framework that enhances LLM by connectiing them to external, dynamic knowledge bases. It retrieves relevant documents or data from an external source and injects them directly into the model's context window alongside the user's prompt.  In short, it allows LLM to treat data sources as knowledge without having to train.

9. Tool/function calling is a capability in LLM that enables them to connect to external code, APIs, databases, and software tools to perform actions or fetch real-time information beyond their static training data.  Instead of executing code directly, LLM acts as an intelligent router.  It analyzes a user's request, determines which tool to use, and outputs a structured JSON object containing the exact function name and argument needed to execute the tool.

10. An AI Agent is an autonomous system powered by LLM that perceive its environment, make decision, execute multi-step plans, and use tools to achieve a specific goal with minimal human intervention.  A standard LLM acts as passive text-in, text-out engine. An Agent operates as a loop driven decision maker that interacts with external databases, APIs, and software environments.  In example,

- Step 1: Goal decomposition and planning
- Step 2: Tools selection & action
- Step 3: Observation & feedback
- Step 4: Iteration or termination:
            - If incomplete or errored: Loop back to Step 1
            - If complete: Presents to the user or terminates

==========================================================================================================================

### Day 2 - First .NET to LLM integration
    *** Make the first .NET → LLM call ***

### Analogy For Dependency Inversion (Above) ###

1. Did the underlying subject change?
    No

2. Did the requested audience change?
    Yes


3. What changed in the responses because of those instructions?
    The answer for question #1 formulate toward generic audience where it provided in-depth analysis of the Dependency Inversion topic without getting into specific details tailored to specific audience.  The answer #2 provided in-depth analysis of the same topic and examples tailored for specific audience -- beginner programmer.  The answer #3 provided in-depth analysis of the same topic with additional information of architecture pattern and example tailored for different audience, senior C# developer.


### Analogy For Conversation State ###

Since LLM has no concept of state, memory or persistence, it can only calculate a probability based on the input text from the current prompt. The model cannot provide the answer for the question "What is my name?" because the second API request does not contain the information supplied in the first request. Therefore, the application owns the conversation state and responsible for maintaining the conversation history and supplying the relevant previous messages as context to subsequent requests.

DAY 2

User
 ↓
Prompt
 ↓
IChatClient
 ↓
LLM
 ↓
Complete Response


===========================================================================================================================

### Day 3 - Conversation History and Streaming
    ***  Build a real multi-turn streaming conversation ***

1. Who owns conversation state: the LLM or the application?
    The application

2. Why should both User and Assistant messages be stored in chatHistory?
    Both User and Assistant messages must be stored in chatHistory which the application supplies that history to the LLM on subsequent requests. Assistant messages are important when later user prompts refer to the information generated by the assistant.

3. What is the difference between GetResponseAsync() and GetStreamingResponseAsync()?
   The GetStreamingResponseAsync() is a Chunk-by-Chunk stream whereas GetResponseAsync() is a Single Complete Payload.  Use GetResponseAsync() when you don't want to show progressive updates to the user.  In other words, you need the complete response before taking the next step in code.  In contrast, use GetStreamingResponseAsync() when you want to reduce perceived latency by the displaying output to the user immediately as it is generated.

4. Why do we use StringBuilder when processing the streaming response?
    Because the chunks arrive one at a time and we don't need to store them temporarily in an array. By append each chunk directly to the StringBuilder as it arrives, it improves the user's experience because they can begin seeing the answer sooner. Moreover, by using StringBuilder, which is mutable type, we can avoid creating unnecessary string allocations.

5. Our chatHistory keeps growing forever. What problems do you think that could eventually cause?
    - Escalating costs: Because it must send the entire past chat history on every single request so the model can remember the context.  A conversation with 100 messages costs a lot more in tokens compare to a conversation with 10 messages.

    - Model performance degraded: When context windows get massive, models would suffer from memory/data lost where they have to pay more attention to certain areas of the conversation while ignoring details at other areas.  Distraction and error can also occur when context windows getting overwhelm with data overload.

    - Latency and response times will increase as the chat history scales into thousands or more tokens, the delay sending a prompt and receiving a response increases significantly.

    Growing chatHistory
       │
       ├──► More input tokens
       │        └──► potentially higher API cost
       │
       ├──► More context
       │        └──► relevant information may become
       │             harder to manage effectively
       │
       └──► Larger requests
                └──► potentially greater latency

    Model
   │
   └── Context Window
           │
           └── finite token capacity



DAY 3

             Application
                 │
        ┌────────┴────────┐
        │   chatHistory   │
        │                 │
        │ System          │
        │ User            │
        │ Assistant       │
        │ User            │
        │ Assistant       │
        └────────┬────────┘
                 │
                 ▼
             IChatClient
                 │
                 ▼
                LLM
                 │
                 ▼
       asynchronous stream
                 │
           ┌─────┴─────┐
           ▼           ▼
        Console    StringBuilder
                       │
                       ▼
                Complete Response
                       │
                       ▼
                  chatHistory


===========================================================================================================================

### Day 4 - Structured output
    *** Turn LLM output into C# data ***

** Structured output controls shape. Application validation controls correctness according to business rules.

LLM produces
{
    "technology": "SQL Server",
    "reason": "...",
    "confidence": 175
}
        │
        ▼
Schema / Deserialization
        │
        │ "Is this structurally valid?"
        ▼
TechnologyRecommendation
        │
        ▼
Application Validation
        │
        │ "Is this semantically/business valid?"
        ▼
Confidence must be 0–100
        │
        ├── YES → continue
        │
        └── NO  → reject / handle


*** Mental note of the difference between Microsoft.Extension.AI, Microsoft.Extensions.AI.OpenAI and Microsoft.Extensions.AI.Abstractions ***

Microsoft.Extensions.AI.Abstractions
          │
          ├── IChatClient
          ├── ChatMessage
          ├── ChatResponse
          └── core abstractions
                 ↑
                 │
Microsoft.Extensions.AI.OpenAI
          │
          └── OpenAI ↔ IChatClient integration


Microsoft.Extensions.AI
          │
          ├── higher-level AI functionality
          └── structured-output extensions
                 │
                 ▼
        GetResponseAsync<T>()


*** Mental note of significant architecture difference of Day 3 and Day 4

Day 3
─────
LLM
 ↓
ChatResponse
 ↓
string
 ↓
Human interprets it


Day 4
─────
LLM
 ↓
ChatResponse<TechnologyRecommendation>
 ↓
TechnologyRecommendation
 ├── Technology
 ├── Reason
 └── Confidence
 ↓
C# application can act on it

*** Mental Note:  *****************************************************************************************************************************************
*** Prompt instructions guide the model. Application validation protects the application.                                                               ***
*** Don't use a nondeterministic LLM to test deterministic business logic. A perfectly structured, perfectly validated LLM response can still be wrong. ***

LLM output
    ↓
Structured output
    ↓
TechnologyRecommendation
    ↓
Application validation
    ↓
Valid C# object


*** Mental Note:  Questions ***************************************************************************************

1. What problem does structured output solve?
    Since LLMs are probabilistic models that naturally generate free-form text, structured output provides a predictable data shape that traditional software can consume programmatically. Instead of parsing arbitrary prose, the application can work with defined fields and types, such as a TechnologyRecommendation C# object. Structured output improves structural predictability, but it does not guarantee that the generated values are factually or semantically correct.

2. What is the difference between:
   - Prompt instruction
   - Structured/schema output
   - Application validation

   They control model output at different layers of the software stack:
        Prompt instruction — guidance layer: Tells the model what we want it to produce or how we want it to behave. It guides the model but should not be treated as enforcement of application business rules.

        Structured/schema output — contract/structure layer: Defines the expected shape and types of the model's response so the result can be consumed programmatically.

        Application validation — business/runtime layer: Determines whether the returned values satisfy the application's actual business rules and are acceptable for further processing.

3. Why shouldn't the application automatically trust an LLM response simply because it successfully deserialized into a C# object?

    Successfully deserializing an LLM response into a C# object only demonstrates that the response conforms sufficiently to the expected structure and types. It does not prove that the values are semantically valid, logically consistent, secure, factually accurate, or correct according to the application's domain. Therefore, structured LLM output should be treated as application input that still requires appropriate validation and verification.    

    Successful deserialization
            │
            ▼
    "The data has the expected shape/type."
            │
            X
            │
            ▼
    "The data must therefore be true."

4. Why should deterministic business rules be tested without relying on an LLM?
    Because testing deterministic business rules using LLM introduces non-determinism, latency, cost, and debuggability issues into tests that should be fast, absolute, and exact.  Based on the Day 4 exercises, keep LLM responsible for unstructured-to-structured translation and the application codebase responsible for executing business rule.

    Probabilistic task
        ↓
    LLM may be appropriate

    Deterministic business rule
        ↓
    Application code

5. Architecture Question: If an AI application needs an authoritative customer's current account balance, where should that value ultimately come from: the LLM or the organization's authoritative data system? Why?

    The value should ultimately come from the organization's authoritative data system, i.e., banking, ERP, transactional database, etc..  This is due to the following reasons:  
    - Authoritative data system tracks precise debit/credit ledger movement concurrently while LLM has no direct connection to real-time.    
    - Authoritative data system guarantees absolute deterministic math while LLM based on plausible-sounding text patterns.
    - Stale data and latency: Dynamic account balance can change multiple times per second while LLM training data reflects a static point in the past.
    - Security, access control and data leakage.

    User
    │
    │ "What's my current balance?"
    ▼
    LLM / AI Application
    │
    │ determines information is required
    ▼
    Authorized Tool / API
    │
    ▼
    Banking System of Record
    │
    │ $7,421.83
    ▼
    Application
    │
    ▼
    LLM may formulate response
    │
    ▼
    "Your available balance is $7,421.83."



************************* Day 4 Mental Note ******************************

                   LLM
                    │
                    │ probabilistic output
                    ▼
             Structured Output
                    │
                    ▼
             C# Typed Object
                    │
                    ▼
          Application Validation
                    │
                    ▼
       ┌────────────────────────┐
       │                        │
 Deterministic             Authoritative
 Business Rules              Data
       │                        │
       ▼                        ▼
   C# Code                System of Record
                         SQL / API / ERP / etc.


===========================================================================================================================

###  Day 5: Architecture and refactoring

******** Program.cs refactoring *********
Program.cs
    │
    │  Composition Root
    │
    │  Selects/configures OpenAI
    │  Registers dependencies
    │
    ▼
RecommendationService
    │
    │  Executes the use case
    │
    ├───────────────┐
    ▼               ▼
IChatClient    TechnologyRecommendationValidator
    │               │
    │               │ owns validation rules
    ▼               │
AI Provider         │
    │               │
    ▼               │
Structured Result ──┘
    │
    ▼
Validated TechnologyRecommendation
    │
    ▼
Program.cs / Presentation

===============================================================

### Day 5 - Architecture and Dependency Injection -- Questions and Answers

1. Why should RecommendationService depend on IChatClient instead
   of OpenAIClient?

    IChatClient provides a provider-agnostic abstraction, which reduces coupling between RecommendationService and a specific AI provider. If the provider changes, RecommendationService can remain unchanged as long as the replacement supports the IChatClient capabilities it uses.

2. What is the responsibility of RecommendationService?

    RecommendationService is responsible for executing the technology-recommendation use case. It uses IChatClient to obtain a structured recommendation, coordinates validation through TechnologyRecommendationValidator, and returns a validated recommendation to its caller.

        RecommendationService
            │
            ├── asks IChatClient for recommendation
            ├── asks Validator to validate it
            └── returns validated result

3. What is the responsibility of TechnologyRecommendationValidator?

   TechnologyRecommendationValidator owns the application's validation rules for TechnologyRecommendation and determines whether a recommendation satisfies those rules.


4. What is the Composition Root, and why is it acceptable for Program.cs to know that we are currently using OpenAI?
    It's a centralized location in an application where all object dependencies are wired together; it is where Dependency Injection can be configured to supply concrete implementations when application runs; APIkeys, endpoints, and client setups belong at the application boundary.  Therefore, it is acceptable for it to know the current provider such as OpenAI as long as this information is NOT leaking down to the service or core business logic level.
    

5. If OpenAI is replaced with another provider that supports IChatClient, which parts of our current application should change and which should remain unchanged?
    The Program.cs / infrastructure configuration is the only part will change while TechnologyRecommendation, TechnologyRecommendationValidator, and RecommendationService remain unchanged.


6. Why did we decide not to create IRecommendationService yet?
    At this point, IRecommendationService does not add any additional value to the architecture yet.  It should be introduced only when multiple implementations, substitution/testing, or abstraction boundary is needed.

7. Explain the difference between owning a responsibility and orchestrating another component that owns that responsibility.
    TechnologyRecommendationValidator is responsible for data validation and RecommendationService orchestrates TechnologyRecommendationValidator to perform the validation process.


===========================================================================================================================

## Week 1 Retrospective
    This first week has taken me through the LLM fundemental concepts -- defintion of LLM, tokens, context window, prompt/messages, RAG, AI agent, etc. -- on day one, to a simmple LLM integration in .NET console app on day 2, to how to reserve conversation history and stream on day 3, to structured output on day 4, and then to architecture and refactoring on day 5.  It was an eye opening experience for a newcomer like myself.  The course layout and concept are extremely helpful even for an experience software developer like me.  I think anyone, including inexperience software developers, can benefit from this type of training if learning to become AI Agentic developer.  


### What I Built
    I learned how to build from a basic .NET console application to a simple but very well design architecture through a well thought out refactoring process.  

### What I Learned
    - How to add packages that relevant to AI development, i.e. Microsoft.Extensions.AI, Microsoft.Extensions.AI.OpenAI, OpenAI, etc.
    - How (and where) to configure to retrieve API key
    - Create a IChatClient object, register it, and where it (ChatClient) should reside.  This is crucial because when we need to change to the provider, the core business and service concept should not be changed.
    
    - RecommendationService
        → owns the recommendation use case
        → orchestrates collaborators

        IChatClient
            → provides the AI abstraction

        TechnologyRecommendationValidator
            → owns validation rules

        Program.cs
            → composition root
            → selects/configures concrete provider
    
    - The difference between Prompt instruction, Structured/schema output, and Application validation.
    - The difference between owning a responsibility and orchestrating another component that owns that responsibility


### Concepts That Are Clear
    To me most concepts are clear and I don't have any problem with any of the concepts.

### Concepts I Need More Practice With
    As I mentioned previously, I don't have any problem with any of the concepts.  One of my weaknesses is to explain or provide definition for these concepts.  It has always being one of my major problems that preventig me from move on to the architecture role.  However, I am enjoying doing heavy lifting of writing code.  So I am ok with it.

### Questions I Still Have   
    I don't have any questions at the moment.  I can always refer to my notes if or when I have questions or need to look up something that I have forgotten or not understand.


.NET Application
       │
       ▼
Application Use Case
       │
       ▼
   IChatClient
       │
       ▼
  AI Provider
       │
       ▼
Structured Output
       │
       ▼
Application Validation
       │
       ▼
Business/Application Logic