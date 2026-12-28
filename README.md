# .NET AI Workbench

**A modular .NET workbench for building reliable, maintainable, and testable AI-enabled applications.**

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![Build](https://img.shields.io/badge/Local%20Build-Passing-brightgreen)
![Tests](https://img.shields.io/badge/Unit%20Tests-45%20Passing-brightgreen)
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

## Implemented Features

### AI Integration

- Microsoft.Extensions.AI abstraction through IChatClient
- OpenAI integration using the OpenAI .NET SDK
- Configurable AI client selection
- Asynchronous response processing
- Streaming AI responses
- Structured output

### Conversation Management

- Multi-turn conversation handling
- Conversation history management
- Conversation context management
- Token counting and context-window management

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
- Error and diagnostic logging

### Development and Testing

- Interactive console workbench
- Simulated AI client for local development
- API-key-free demonstration mode
- Automated unit testing using xUnit
- Fake AI clients for deterministic testing
- Streaming and failure simulation

## System Architecture

The solution separates the interactive application, AI service
components, infrastructure, and automated tests.

```text
AIWorkbench
    |
    v
AIConversationService
    |
    +-- Conversation Management
    |
    +-- Context Management
    |
    +-- Token Counting
    |
    v
ResilientChatClient
    |
    v
IChatClient
    |
    +-- OpenAI Chat Client
    |
    +-- Development Fake Chat Client
```

The application uses the IChatClient abstraction to reduce coupling
between application services and the underlying AI provider.

The simulated AI client enables development and testing without
requiring external AI service access or API usage charges.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application runtime and framework |
| Microsoft.Extensions.AI | AI client abstraction |
| OpenAI .NET SDK | LLM integration |
| Polly | Resilience and retry strategies |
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
    |
    |-- AIWorkbench/
        |-- Infrastructure/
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

The application supports a simulated AI client that does not require
an OpenAI API key or consume API tokens.

Verify that `src/AIWorkbench/appsettings.json` contains:

```json
{
  "AI": {
    "UseFakeClient": true
  }
}
```

Start the application:

```bash
cd src/AIWorkbench
dotnet run
```

### Example Console Session

```text
AIWorkbench services initialized successfully!

AIWorkbench - Interactive Chat
Type 'exit' to quit.

You: Hello

AI: Hello! This is a simulated streaming response from AIWorkbench.

You: How are you?

AI: Hello! This is a simulated streaming response from AIWorkbench.

You: exit
AIWorkbench closed.
```

The simulated client intentionally returns a predefined response.
It demonstrates the application's execution and streaming pipeline
without connecting to an external AI provider.

## Running with OpenAI Integration

The application also supports integration with OpenAI.

From the `src/AIWorkbench` directory, configure your own API key
using .NET User Secrets:

```bash
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_API_KEY"
```

Update `appsettings.json`:

```json
{
  "AI": {
    "UseFakeClient": false
  }
}
```

Start the application:

```bash
dotnet run
```

Live AI integration requires a valid OpenAI API key, network access,
and access to the configured model.

API usage charges may apply. Live OpenAI integration has not been
revalidated as part of the current portfolio release verification.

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

### Latest Local Verification

| Quality Metric | Result |
|---|---|
| Projects compiled | 3 |
| Build errors | 0 |
| Build warnings | 0 |
| Total unit tests | 45 |
| Passed | 45 |
| Failed | 0 |
| Skipped | 0 |
| Unit test pass rate | 100% |
| Demonstration-mode smoke test | Passed |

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

### Planned Enhancements

- [ ] Dedicated reusable AI class library
- [ ] Persistent conversation storage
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

This project is under active development.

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