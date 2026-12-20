# .NET Production AI Pipeline

This repository is a production-style AI pipeline proof of concept (POC) built with ASP.NET Core and developed as a LinkedIn series. It starts with a small API and evolves toward the components and engineering practices used in a production-oriented AI application.

## What this proves — and what it does not

The current POC demonstrates a structured chat API contract, basic empty-question validation, dependency injection, and a replaceable mock model client. It uses synthetic data only. It does not prove production readiness, connect to a real AI model or data store, or provide production handling of real users or their data.

## Current status

**Part 1: baseline API with mock model client.** The API exposes `GET /health` and `POST /api/chat`; the chat endpoint returns a structured response from a deterministic mock client.

## Architecture overview

The intended pipeline has seven layers. Part 1 implements only basic input validation and the mock model-client contract; the remaining capabilities are planned.

| Layer | Status | Part 1 scope |
| --- | --- | --- |
| Input guardrails | Implemented (basic) | Rejects an empty or whitespace-only question; advanced guardrails are planned. |
| Cache | Planned | No cache is implemented. |
| RAG | Planned | No retrieval or vector search is implemented. |
| Model gateway | Implemented (mock only) | `IChatModelClient` and `MockChatModelClient`; no real model integration. |
| Output validation | Planned | No output safety or schema validation beyond the response contract. |
| Observability | Planned | No application tracing, metrics, or AI telemetry. |
| Evals | Planned | No evaluation datasets or automated quality evaluation. |

See [docs/architecture.md](docs/architecture.md) for the layer flow and current implementation details.

## Prerequisites

- .NET 10 SDK
- Docker Desktop (optional for later parts)

## Run locally

From the repository root:

```shell
dotnet build
dotnet test
dotnet run --project src/AiPipeline.Api --urls http://localhost:5080
```

The API will be available at `http://localhost:5080`.

### Sample requests

Health check:

```http
GET http://localhost:5080/health
Accept: application/json
```

Valid chat request:

```http
POST http://localhost:5080/api/chat
Content-Type: application/json

{
  "question": "What skills are listed in the synthetic profile?"
}
```

Empty-question request (returns `400 Bad Request`):

```http
POST http://localhost:5080/api/chat
Content-Type: application/json

{
  "question": "   "
}
```

You can also run the requests in [samples/requests.http](samples/requests.http).

### Sample structured response

```json
{
  "answer": "Synthetic answer for: What skills are listed in the synthetic profile?",
  "citations": [
    "synthetic-profile.md#overview"
  ],
  "confidence": 0.86,
  "cached": false,
  "model": "mock",
  "requestId": "generated-request-id"
}
```

## Project structure

```text
.
├── .env.example
├── LICENSE
├── README.md
├── docs/
│   └── architecture.md
├── samples/
│   ├── requests.http
│   └── synthetic-documents/
│       └── synthetic-profile.md
├── src/
│   ├── AiPipeline.Api/
│   │   ├── Controllers/
│   │   │   ├── ChatController.cs
│   │   │   └── HealthController.cs
│   │   └── Program.cs
│   ├── AiPipeline.Core/
│   │   ├── Abstractions/
│   │   │   └── IChatModelClient.cs
│   │   ├── Contracts/
│   │   │   ├── ChatRequest.cs
│   │   │   └── ChatResponse.cs
│   │   └── Validation/
│   │       └── ChatRequestValidator.cs
│   └── AiPipeline.Infrastructure/
│       └── Chat/
│           └── MockChatModelClient.cs
└── tests/
    └── AiPipeline.Tests/
        └── MockChatModelClientTests.cs
```

## Configuration

The `.env.example` file lists environment variable names for possible future integrations. Values are intentionally blank; the Part 1 mock API does not require configuration.

```text
AZURE_OPENAI_ENDPOINT
AZURE_OPENAI_API_KEY
AZURE_OPENAI_CHAT_DEPLOYMENT
AZURE_OPENAI_EMBEDDING_DEPLOYMENT
AZURE_SEARCH_ENDPOINT
AZURE_SEARCH_API_KEY
AZURE_SEARCH_INDEX_NAME
REDIS_CONNECTION_STRING
POSTGRES_CONNECTION_STRING
```

## Security notes

- Use synthetic documents only in this POC.
- Do not add secrets or credentials to the repository.
- Keep local secrets outside Git; `.env` and common local secret files are ignored.
- Configure budget alerts before using Azure resources.

## Article index

Part 1 is published. Part 2 input guardrails are implemented locally; the article is pending. Parts 3-7 are planned.

| Part | Topic | Status | Article |
| --- | --- | --- | --- |
| 1 | Baseline API and mock model client | Published | [Read article](https://www.linkedin.com/pulse/from-python-prototype-enterprise-net-building-production-sarath-tata-7fese) |
| 2 | Input guardrails | Planned | [Placeholder](#article-link-placeholder) |
| 3 | Cache | Planned | [Placeholder](#article-link-placeholder) |
| 4 | Retrieval-augmented generation (RAG) | Planned | [Placeholder](#article-link-placeholder) |
| 5 | Model gateway | Planned | [Placeholder](#article-link-placeholder) |
| 6 | Output validation and observability | Planned | [Placeholder](#article-link-placeholder) |
| 7 | Evals | Planned | [Placeholder](#article-link-placeholder) |

## License

This project is licensed under the [MIT License](LICENSE).
