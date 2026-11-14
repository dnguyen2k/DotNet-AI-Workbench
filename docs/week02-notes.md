### Day 1 - Cancellation fundamentals & CancellationToken: understand why AI calls need cancellation, trace a token through the application, modify RecommendationService, and deliberately cancel a request.

### Day 2 - Timeout + failure classification
1. User cancellation vs. timeout — same cancellation mechanism, different meanings.
2. CancellationTokenSource — creates and controls cancellation.
3. Cancel() vs. CancelAfter() — explicit cancellation versus time-based cancellation.
4. CreateLinkedTokenSource() — combines multiple cancellation signals so either can stop the same operation.

userCancellationSource.Token ───┐
                                │
                                ├──► linkedSource.Token
                                │         │
timeoutSource.Token ────────────┘         ▼
                                 RecommendationService
                                          │
                                          ▼
                                      IChatClient

5. IsCancellationRequested — lets the caller determine which source triggered cancellation.

User cancels
     ↓
linkedSource is canceled
     ↓
AI operation stops

          OR

30-second timeout expires
     ↓
linkedSource is canceled
     ↓
AI operation stops

6. OperationCanceledException / TaskCanceledException — and why TaskCanceledException derives from OperationCanceledException.
7. Cancellation propagation through
    Program → RecommendationService → IChatClient → Provider

8. Failure classification — cancellation, timeout, transient failures, and non-transient failures should not all be treated alike.
9. Retry thinking — 500/502/503/429 may be transient; 401 generally shouldn't be blindly retried.
10. Cancellation-aware retries — if the caller cancels during a retry delay, we stop rather than continue retrying.
11. Why unlimited retries are dangerous.


### Day 3 - Retry & resilience implementation

What we learned                 Polly concept
────────────────────────────────────────────────
Which failures are transient → ShouldHandle
Limited retries              → MaxRetryAttempts
1s, 2s, 4s...                → Exponential backoff
Avoid synchronized retries   → UseJitter
Wait before trying again     → Delay

401 Unauthorized -- Do Not Retry
429 Too Many Requests -- Retry, respecting provider guidance
500 Internal Server Error -- Retry, but only a limited number of times
503 Service Unavailable -- Retry, but only a limited number of times
OperationCanceledException caused by caller cancellation  -- Do Not Retry

AI Request
    │
    ▼
Resilience Pipeline
    │
    ├── Is this failure transient?
    │       │
    │       ├── NO ──► Fail immediately
    │       │
    │       └── YES
    │             ↓
    │          Retry?
    │             ↓
    │       Backoff + Jitter
    │             ↓
    │       Respect Retry-After
    │             ↓
    │       Cancellation requested?
    │          │        │
    │         YES       NO
    │          │        │
    │         STOP    Retry
    │
    ▼
AI Provider


Failure occurs
     │
     ▼
Is failure potentially transient?
     │
     ├── NO ──────────────► Don't retry
     │
    YES
     │
     ▼
Is operation safe to repeat?
     │
     ├── NO ──────────────► Don't blindly retry
     │
    YES
     │
     ▼
Limited retry
+ backoff
+ jitter
+ cancellation


## The reason we are going with Polly route is because Microsoft.Extensions.Http.Resilence libraries build on Polly and integrate resilience more naturally into the .NET dependency-injection/HttpClient ecosystem. 
Polly
  │
  │  Core resilience library
  │
  ├── Retry
  ├── Timeout
  ├── Circuit Breaker
  ├── Rate Limiting
  └── ResiliencePipeline
       ▲
       │
Microsoft.Extensions.Resilience
       ▲
       │
Microsoft.Extensions.Http.Resilience
       │
       ▼
Convenient .NET integration for HttpClient


Resilience Handler
      │
      ├── What failures should I handle?
      ├── Is this operation safe to repeat?
      ├── How many retries?
      ├── How long between attempts?
      │      ├── Backoff
      │      └── Jitter
      ├── Is there a Retry-After?
      ├── Has the caller canceled?
      ├── Has our time budget expired?
      └── Is the dependency unhealthy enough
             to open the circuit?


OpenAI Server
     │
     │ HTTP 401
     ▼
OpenAI SDK / System.ClientModel
     │
     │ converts response to
     ▼
ClientResultException
     │
     ▼
IChatClient
     │
     ▼
RecommendationService
     │
     │ doesn't swallow it
     ▼
Program.cs
     │
     ▼
catch (Exception ex)

## With Jitter set to true
ShouldHandle
     │
     └── WHAT should we retry?

MaxRetryAttempts
     │
     └── HOW MANY retries?

Exponential Backoff
     │
     └── HOW LONG should repeated failures
         make us back off?

Jitter
     │
     └── HOW do we avoid synchronized retries?


Day 1
CancellationToken
      ↓
"How does an operation know
the caller wants it stopped?"

Day 2
Linked cancellation + timeout
      ↓
"When should the overall
operation stop?"

Day 3
Polly resilience
      ↓
"Retries and backoff must also
respect that cancellation."

## Decorator Pattern
RecommendationService
        │
        │ depends only on
        ▼
     IChatClient
        ▲
        │
ResilientChatClient       ← decorator
        │
        │ wraps
        ▼
Actual IChatClient
        │
        ▼
 OpenAI Provider

 ## ====

 RecommendationService
        ↓
    IChatClient
        ↓
LoggingChatClient
        ↓
ResilientChatClient
        ↓
Actual OpenAI ChatClient


## CancellationToken Propagate projection ==========

User clicks Cancel / Timeout expires
              │
              ▼
      CancellationToken
              │
              ▼
       Polly pipeline
              │
              ▼
   ResilientChatClient
              │
              ▼
        InnerClient
              │
              ▼
      OpenAI request
              X
             STOP
              │
              ▼
 OperationCanceledException
              │
              ▼
     propagates upward
              │
              ▼
      caller / UI handles it

Cancellation should propagate downward to stop the work; the cancellation result/exception propagates upward so the caller can respond appropriately.



Desired behavior → draw the runtime chain → translate the chain into registration order.

.Use(A)
.Use(B)
.Use(C)

Runtime:
A → B → C → Provider


### Day 4 - Logging & Observability