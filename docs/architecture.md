# Architecture

## Intended seven-layer flow

The planned request path is:

```text
HTTP request
    ↓
1. Input guardrails
    ↓
2. Cache
    ↓
3. RAG
    ↓
4. Model gateway
    ↓
5. Output validation
    ↓
6. Observability
    ↓
7. Evals (offline and release-time quality checks)
```

Observability is intended to collect signals across the request path, and evals are intended to assess quality outside the individual request path. This is a roadmap, not a claim that the full pipeline is implemented.

## Part 1 implementation

Part 1 provides an ASP.NET Core controller API:

1. `GET /health` returns a simple healthy status.
2. `POST /api/chat` rejects an empty or whitespace-only question with `400 Bad Request`.
3. Valid requests call the `IChatModelClient` abstraction.
4. The registered `MockChatModelClient` returns a deterministic synthetic answer, citation, confidence, cache flag, model name, and generated request ID.

The response contract is `ChatResponse`; the request contract is `ChatRequest`. No real model, cache, retrieval store, telemetry pipeline, output moderation, or evaluation system is connected in Part 1.

## Part 2 implementation

Part 2 adds a deterministic input guardrail before the model-client call:

1. Whitespace is normalized for checks and allowed questions receive a clean, normalized sanitized value.
2. Known prompt-injection phrases are blocked case-insensitively.
3. Email addresses, US phone numbers, SSN-like numbers, and card-like 13-19 digit sequences are masked before the model sees them.
4. Blocked requests return a safe `input_blocked` JSON error and do not call the model.

These are deterministic baseline guardrails, not complete protection or a claim of production safety.

## Layer status

| Layer | Status | Notes |
| --- | --- | --- |
| Input guardrails | Implemented (deterministic baseline) | Empty/whitespace validation plus known prompt-injection blocking and personal-data masking. |
| Cache | Planned | Responses are not cached; `cached` is always `false`. |
| RAG | Planned | No document retrieval or embedding/search flow exists yet. The sample profile is synthetic reference material only. |
| Model gateway | Implemented (mock only) | Core interface and infrastructure mock exist; no external model provider is used. |
| Output validation | Planned | The API returns the mock response contract without additional output checks. |
| Observability | Planned | No tracing, metrics, or AI-specific telemetry is included. |
| Evals | Planned | No evaluation harness or quality dataset is included. |

All sample documents and responses are synthetic. The current implementation is a POC baseline with deterministic guardrails, not a production service for real users or data.
