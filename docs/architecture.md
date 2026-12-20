# Architecture

## Current request flow and planned layers

The current request path is:

```text
User
    ↓
Empty-question validation
    ├── empty → 400 Bad Request
    └── non-empty
    ↓
Deterministic input guardrail
    ├── blocked prompt injection → 400 input_blocked
    └── allowed → sanitized question
    ↓
Mock model client
    ↓
Structured response
```

Cache, RAG, real model-gateway integration, output validation, and observability are planned and are not in the current request path. Evals are planned offline and at release time, not as part of an individual request. This is a roadmap, not a claim that the full pipeline is implemented.

## Baseline API

The ASP.NET Core controller API:

1. `GET /health` returns a simple healthy status.
2. `POST /api/chat` rejects an empty or whitespace-only question with `400 Bad Request`.
3. Non-empty questions pass through the deterministic input guardrail.
4. Allowed, sanitized questions call the `IChatModelClient` abstraction.
5. The registered `MockChatModelClient` returns a deterministic synthetic answer, citation, confidence, cache flag, model name, and generated request ID.

The response contract is `ChatResponse`; the request contract is `ChatRequest`. The model gateway is mock-only: no real model, cache, retrieval store, telemetry pipeline, output validation, or evaluation system is connected.

## Part 2 implementation

Part 2 implements a deterministic input guardrail before the model-client call:

1. Whitespace is normalized for checks and allowed questions receive a clean, normalized sanitized value.
2. Known prompt-injection phrases are blocked case-insensitively.
3. Email addresses, US phone numbers, SSN-like numbers, and card-like 13-19 digit sequences are masked before the model sees them.
4. Blocked requests return a safe `input_blocked` JSON error and do not call the model.

These deterministic guardrails are a baseline, not complete protection or a claim of production safety.

## Layer status

| Layer | Status | Notes |
| --- | --- | --- |
| Input guardrails | Implemented (deterministic) | Empty/whitespace validation plus known prompt-injection blocking and email/phone/SSN-like/card-like data masking. |
| Cache | Planned | Responses are not cached; `cached` is always `false`. |
| RAG | Planned | No document retrieval or embedding/search flow exists yet. The sample profile is synthetic reference material only. |
| Model gateway | Implemented (mock only) | Core interface and infrastructure mock exist; no real model integration is connected. |
| Output validation | Planned | The API returns the mock response contract without additional output checks. |
| Observability | Planned | No tracing, metrics, or AI-specific telemetry is included. |
| Evals | Planned | No evaluation harness or quality dataset is included. |

All sample documents and responses are synthetic. The current implementation is a POC baseline with deterministic guardrails, not a production service for real users or data; deterministic guardrails are not complete protection.
