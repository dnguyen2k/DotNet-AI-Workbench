# .NET AI Workbench

**A modular .NET workbench for building reliable, maintainable, and testable AI-enabled applications.**

Version 2.0 introduces an interactive terminal experience for exploring AI integration, conversation management, and observability.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![Build](https://img.shields.io/badge/Local%20Build-Passing-brightgreen)
![Tests](https://img.shields.io/badge/Unit%20Tests-54%20Passing-brightgreen)
![Status](https://img.shields.io/badge/Status-Active%20Development-blue)

## Overview

.NET AI Workbench is an independent software engineering portfolio
project demonstrating the integration of Large Language Models (LLMs)
into modern .NET applications.

The project emphasizes production-oriented engineering practices,
including modular architecture, dependency injection, asynchronous
programming, resilience, observability, secure configuration, and
automated testing.

Its objective is to establish a reusable foundation for developing
AI-enabled enterprise applications while progressively exploring
advanced AI engineering capabilities.

## Interactive Workbench 2.0

The Spectre.Console interface provides keyboard-driven menus and the following
features:

| Feature | Behavior |
|---|---|
| Interactive AI Chat | Stream responses in Demo or Live AI Mode |
| Conversation History | Review stored messages by role |
| Clear Conversation | Reset conversation messages with confirmation while retaining the system prompt |
| System Prompt Configuration | Set, replace, or remove a custom system prompt |
| Token Usage & Statistics | View estimated tokens and message counts by role |
| Response Metrics | Time to first nonempty fragment, total streaming duration, and fragment count |
| Startup Mode Selection | Choose Demo Mode, Live AI Mode, or Exit |

Demo Mode is the first startup option and requires no API credentials.
It uses deterministic, topic-based responses rather than a language model.
Conversation state is held in memory for the current application session.

## Implemented Features

### AI Integration

- Microsoft.Extensions.AI abstraction through IChatClient
- OpenAI integration using the OpenAI .NET SDK
- User-selected AI client at startup
- Asynchronous response processing
- Streaming AI responses
- Structured output

### Conversation Management

- Multi-turn conversation handling
- Conversation history management
- Conversation context management
- Token counting and application-defined input token budgeting
- Configurable system prompts and conversation reset

### Reliability and Resilience

- Cooperative cancellation using CancellationToken
- Timeout handling
- Failure classification
- Retry strategies using Polly
- Streaming failure handling
- Protection against inappropriate retries after partial streaming output

### Software Architecture

- Dependency injection
- Interface-based abstractions
- Separation of concerns
- Modular service components
- Configurable AI provider integration
- Testable application services

### Observability

- Microsoft.Extensions.Logging
- Correlation identifiers
- Operation timing
- Streaming response timing and fragment counts
- Estimated token counts by message role
- Error and diagnostic logging

### Development and Testing

- Interactive console workbench with Spectre.Console
- Topic-sensitive simulated AI client for local development
- API-key-free demonstration mode
- Automated unit testing using xUnit
- Fake AI clients for deterministic testing
- Streaming and failure simulation

## System Architecture

The solution separates the interactive application, AI service
components, infrastructure, and automated tests.

```text
AIWorkbench
  |-- Program.cs (configuration and dependency injection)
  |-- WorkbenchConsole (interactive presentation)
  |      |-- ConversationManager (history and system prompt)
  |      |-- ITokenCounter (estimated stored tokens)
  |      +-- AIConversationService
  |             |-- ConversationManager
  |             |-- ConversationContextManager
  |             |-- ITokenCounter
  |             +-- IChatClient
  |                    |-- Demo: DevelopmentFakeChatClient
  |                    +-- Live: ResilientChatClient -> OpenAI client
  |
AIChat.Tests -> AIWorkbench and 01-AI-Chat
```

The application uses the IChatClient abstraction to reduce coupling
between application services and the underlying AI provider.

The simulated AI client enables development and testing without
requiring external AI service access or API usage charges.

The console and AI conversation service share the same in-memory
ConversationManager instance through dependency injection. The core AI
services do not depend on Spectre.Console. This singleton state is designed
for a single-user console session; a future multi-user API will require
conversation isolation.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application runtime and framework |
| Microsoft.Extensions.AI | AI client abstraction |
| OpenAI .NET SDK | LLM integration |
| Polly | Resilience and retry strategies |
| Spectre.Console | Interactive terminal menus and formatted output |
| Microsoft.Extensions.DependencyInjection | Dependency injection |
| Microsoft.Extensions.Configuration | Application configuration |
| Microsoft.Extensions.Logging | Logging and observability |
| .NET User Secrets | Local development credential management |
| xUnit | Automated unit testing |
| Git / GitHub | Source control |

## Repository Structure

```text
DotNet-AI-Workbench/
|
|-- README.md
|-- LICENSE
|-- .gitignore
|
|-- docs/
|
|-- src/
    |
    |-- 01-AI-Chat/
    |   |-- 01-AI-Chat.slnx
    |   |-- Infrastructure/
    |   |-- Services/
    |   |-- Program.cs
    |
    |-- AIChat.Tests/
    |   |-- ConversationManagerTests.cs
    |   |-- DevelopmentFakeChatClientTests.cs
    |
    |-- AIWorkbench/
        |-- Infrastructure/
        |   |-- DevelopmentFakeChatClient.cs
        |-- Presentation/
        |   |-- WorkbenchConsole.cs
        |-- AIWorkbench.csproj
        |-- appsettings.json
        |-- Program.cs
```

### Project Responsibilities

| Project | Responsibility |
|---|---|
| 01-AI-Chat | Core AI services, conversation management, and infrastructure |
| AIWorkbench | Interactive console application and service configuration |
| AIChat.Tests | Automated unit tests and test-support components |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- Visual Studio or Visual Studio Code (optional)
- OpenAI API key (optional for live AI integration)

### Clone the Repository

```bash
git clone https://github.com/dnguyen2k/DotNet-AI-Workbench.git
cd DotNet-AI-Workbench
```

### Build the Solution

From the repository root:

```bash
dotnet build src/01-AI-Chat/01-AI-Chat.slnx
```

### Run the Automated Tests

```bash
dotnet test src/01-AI-Chat/01-AI-Chat.slnx
```

## Running in Demonstration Mode

From the repository root:

```bash
cd src/AIWorkbench
dotnet run
```

Select **Demo Mode (No API key required)** using the arrow keys and Enter.
No configuration changes or API credentials are required. The former
`AI:UseFakeClient` setting no longer controls interactive startup.

### Example Console Session

The following is representative output (formatting simplified):

```text
Select an operating mode:
> Demo Mode (No API key required)

AI Workbench
Interactive AI Development Platform
Operating Mode: Demo Mode

What would you like to do?
> Interactive AI Chat

You: Hello
AI: Hello! Welcome to AI Workbench. How can I help you today?

You: What is dependency injection?
AI: Dependency injection is a design pattern that provides an object's
    dependencies externally. It promotes loose coupling, maintainability,
    and testability.

You: exit
```

Enter `exit` inside chat to return to the main menu. Choose **Exit**
from the main menu to close the application. Restart the application
to select a different operating mode.

Supported demonstration topics include C#, SQL Server, REST APIs,
dependency injection, unit testing, and Agentic AI. Try asking
“What can you do?” for supported topics. Other questions receive a
predefined fallback response.

### Conversation Context and Statistics

- A system prompt is a behavioral instruction for the live AI model.
  Demo Mode stores it but does not interpret it.
- Clear Conversation removes non-system messages. Enter `/clear` in
  System Prompt Configuration to remove the custom system prompt itself.
- Stored conversation history can exceed the application's 1,000-token
  estimated input budget: context is selected per request, while history
  is retained in memory.
- The token statistics represent estimates for stored messages, not
  actual provider billing or cumulative token usage.
- Response metrics measure elapsed streaming time and text fragments,
  not individual model tokens. Demo timings reflect simulated delays.

## Running with OpenAI Integration

From the `src/AIWorkbench` directory, configure your own valid API key
using .NET User Secrets:

```bash
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_API_KEY"
dotnet run
```

Select **Live AI Mode (OpenAI)** and confirm the notice about sending
messages to OpenAI and possible API charges. If a key is not configured,
the application returns to mode selection.

Live integration requires a valid OpenAI API key, network access,
and access to the configured model (`gpt-5-mini`).

API usage charges may apply. Successful live API communication has not
been revalidated for this release because valid credentials were not
configured during verification. Demo Mode remains fully usable offline
after dependencies have been restored.

## Automated Testing and Code Quality

The solution uses xUnit to verify application behavior and support
safe refactoring.

Testing includes areas such as:

- AI conversation services
- Conversation context management
- Token counting
- AI client behavior
- Resilience and failure handling
- Cancellation
- Streaming response handling
- System prompt replacement, removal, and preservation during conversation reset
- Demo response matching, latest-user-message selection, and streaming consistency

### Latest Local Verification

| Quality Metric | Result |
|---|---|
| Projects compiled | 3 |
| Build errors | 0 |
| Total unit tests | 54 |
| Passed | 54 |
| Failed | 0 |
| Skipped | 0 |
| Unit test pass rate | 100% |
| Demonstration-mode smoke test | Passed |
| Interactive history, system prompt, and token statistics | Passed (manual) |
| Startup mode selection | Passed (manual) |
| Live API communication | Not revalidated |

These results reflect the latest local verification and are not
automatically generated CI or code coverage metrics.

## Security and Configuration

The project follows security-conscious development practices:

- External API credentials are supplied through .NET User Secrets.
- Application configuration is separated from source code.
- API keys are not required for demonstration mode.
- Sensitive credentials should never be committed to source control.
- Development and testing can be performed using simulated AI clients.

.NET User Secrets is intended for local development. Production
deployments should use an appropriate managed secret store.

## Engineering Principles

The project emphasizes:

- Separation of concerns
- Dependency inversion
- Interface-based programming
- Maintainability and extensibility
- Asynchronous programming
- Defensive error handling
- Secure configuration
- Testability
- Reliability and observability
- Incremental development

## Development Roadmap

### Current Foundation

- [x] .NET and LLM integration
- [x] AI client abstraction
- [x] Dependency injection
- [x] Asynchronous streaming
- [x] Structured output
- [x] Cancellation and timeout handling
- [x] Retry and resilience strategies
- [x] Logging and observability
- [x] Conversation management
- [x] Token and context management
- [x] Automated unit testing
- [x] Interactive AI workbench
- [x] Simulated AI client
- [x] Spectre.Console interactive menus
- [x] Conversation history and reset controls
- [x] System prompt configuration
- [x] Estimated token statistics and streaming metrics
- [x] Demo/Live mode selection at startup

### Planned Enhancements

- [ ] Dedicated reusable AI class library
- [ ] Persistent conversation storage (SQL Server)
- [ ] Angular web interface
- [ ] Embeddings and vector search
- [ ] Retrieval-Augmented Generation (RAG)
- [ ] Tool and function calling
- [ ] Agentic AI workflows
- [ ] Model Context Protocol (MCP)
- [ ] AI security and evaluation
- [ ] ASP.NET Core Web API integration
- [ ] Continuous integration and automated quality checks
- [ ] Azure deployment

## About the Developer

**Daniel Nguyen**

Software developer with extensive experience designing, developing,
and maintaining enterprise applications using C#, .NET, ASP.NET Core,
REST APIs, SQL Server, and modern software engineering practices.

.NET AI Workbench extends that enterprise development experience into
AI application engineering, with an emphasis on integrating emerging
AI technologies into reliable and maintainable software solutions.

GitHub: https://github.com/dnguyen2k

## Project Status

This project is under active development. Version 2.0 adds interactive console capabilities and nine additional automated tests.

New capabilities are introduced incrementally, with an emphasis on
architectural quality, automated testing, and practical enterprise
application development.

## License

This project is licensed under the MIT License.

Copyright (c) 2026 Daniel Nguyen.

See the [LICENSE](LICENSE) file for details.

Third-party dependencies remain subject to their respective
licenses, including MIT, Apache-2.0, and BSD-3-Clause.
Applicable copyright, attribution, and notice requirements
must be preserved when redistributing those dependencies.