# .NET AI Learning Journey

## Overview

This repository documents my hands-on journey learning how to design and build
AI-enabled applications using C#, .NET, and modern Large Language Model (LLM)
technologies.

My background is in enterprise software development, primarily using C#,
ASP.NET Core, SQL Server, APIs, and application architecture.

The purpose of this project is to extend that experience into AI application
engineering by learning how LLMs can be integrated into production-oriented
.NET applications.

## Learning Goals

The major areas covered in this learning program include:

- Large Language Model (LLM) fundamentals
- Microsoft.Extensions.AI
- Prompt and message handling
- Structured output
- Embeddings and vector search
- Retrieval-Augmented Generation (RAG)
- Tool/function calling
- Agentic workflows
- Model Context Protocol (MCP)
- AI security and evaluation
- Observability and reliability
- Azure deployment


## Progress

- [x] Week 1 - Day 1: LLM fundamentals
- [x] Week 1 - Day 2: First .NET to LLM integration
- [x] Week 1 - Day 3: Conversation history and streaming
- [x] Week 1 - Day 4: Structured output
- [x] Week 1 - Day 5: Architecture and refactoring

- [x] Week 2 - Day 1: Cancellation fundamentals & CancellationToken
- [x] Week 2 - Day 2: Timeout + failure classification
- [x] Week 2 - Day 3: Retry & resilience implementation
- [x] Week 2 - Day 4: Logging & observability
- [x] Week 2 - Day 5: Testing + architecture/refactor/review

- [ ] Week 3 - Day 1: Conversation history
- [ ] Week 3 - Day 2: Context windows and tokens
- [ ] Week 3 - Day 3: Conversation management
- [ ] Week 3 - Day 4: Persistent conversations
- [ ] Week 3 - Day 5: Testing and architecture review

## Documentation

Learning notes and architectural documentation are maintained in the
`docs` directory.

## Current Focus

**Week 1: .NET to LLM Foundations**

Current objective:

> Build a simple .NET application that communicates with an LLM through
> `Microsoft.Extensions.AI` and understand every layer involved in that
> interaction.


## Technology Stack

The primary technologies used throughout the projects will include:

- C#
- .NET
- ASP.NET Core
- Blazor
- Microsoft.Extensions.AI
- SQL Server
- Azure
- Git / GitHub

Additional technologies will be introduced as the projects require them.

## Repository Structure

```text
DotNet-AI-Learning/
│
├── README.md
│
├── docs/
│   └── week01-notes.md
│
└── src/
    └── 01-AI-Chat/

```

## Projects 

### 01 - AI Chat

**Status:** Done

The first project explores the fundamentals of connecting a .NET application
to a Large Language Model.

The project will demonstrate:

- Connecting a .NET application to an LLM
- Using `IChatClient`
- Sending prompts and receiving responses
- Conversation history
- Streaming responses
- Structured output
- Dependency injection
- Configuration and secure secret management


## Architecture

User
  |
  v
.NET Application
  |
  v
IChatClient
  |
  v
AI Provider
  |
  v
Large Language Model


## Learning Approach

## Progress

## Documentation

## Current Focus