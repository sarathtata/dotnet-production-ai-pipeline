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
    └── allowed → sanitized question (including PII masking)
    ↓
Exact in-memory cache lookup (SHA-256 of normalized sanitized question)
    ├── hit → cached answer, citations, confidence, and model; new request ID
    └── miss
        ↓
    Mock model client
        ↓
    Store response in cache
    ↓
Structured response
```

The exact in-memory cache is part of the current request path. Semantic caching is planned after embeddings/RAG, along with RAG, real model-gateway integration, output validation, and observability. Evals are planned offline and at release time, not as part of an individual request. This is a roadmap, not a claim that the full pipeline is implemented.

## Baseline API

The ASP.NET Core controller API:

1. `GET /health` returns a simple healthy status.
2. `POST /api/chat` rejects an empty or whitespace-only question with `400 Bad Request`.
3. Non-empty questions pass through the deterministic input guardrail; blocked requests return `400 input_blocked` before any cache access.
4. Allowed questions are sanitized, then looked up in the exact in-memory answer cache.
5. Cache hits return the cached answer, citations, confidence, and model with `cached: true` and a new request ID.
6. Cache misses call the `IChatModelClient` abstraction; the registered `MockChatModelClient` returns a synthetic response, which is stored and returned with `cached: false`.
7. `GET /api/cache/stats` returns cache hits, misses, entries, and hit rate.

The response contract is `ChatResponse`; the request contract is `ChatRequest`. The model gateway is mock-only: no real model, retrieval store, telemetry pipeline, output validation, or evaluation system is connected.

## Part 2 implementation

Part 2 implements a deterministic input guardrail before the model-client call:

1. Whitespace is normalized for checks and allowed questions receive a clean, normalized sanitized value.
2. Known prompt-injection phrases are blocked case-insensitively.
3. Email addresses, US phone numbers, SSN-like numbers, and card-like 13-19 digit sequences are masked before the model sees them.
4. Blocked requests return a safe `input_blocked` JSON error and do not call the model.

These deterministic guardrails are a baseline, not complete protection or a claim of production safety.

## Part 3 implementation

Part 3 adds an exact in-memory answer cache with a ten-minute default TTL. Cache keys are SHA-256 hashes of trimmed, whitespace-collapsed, lower-invariant sanitized questions; raw question text is not used as the key. Cache lookup occurs only after validation and guardrail evaluation, so blocked questions never read or write the cache, and PII is masked before cache lookup. Expired entries are removed on lookup or stats inspection. The cache is process-local and is not a distributed or semantic cache; semantic caching is planned after embeddings/RAG.

`GET /api/cache/stats` reports `hits`, `misses`, `entries`, and `hitRate`, where `hitRate` is zero until there has been a lookup.

## Security notes

Only the SHA-256 hash of a normalized sanitized question is used as the cache dictionary key. Blocked requests never access the cache, and raw PII is masked before lookup or storage, so raw PII values are not cached.

## Layer status

| Layer | Status | Notes |
| --- | --- | --- |
| Input guardrails | Implemented (deterministic) | Empty/whitespace validation plus known prompt-injection blocking and email/phone/SSN-like/card-like data masking. |
| Cache | Implemented (exact in-memory) | Ten-minute default TTL; SHA-256 key from normalized sanitized question. Semantic cache is planned after embeddings/RAG. |
| RAG | Planned | No document retrieval or embedding/search flow exists yet. The sample profile is synthetic reference material only. |
| Model gateway | Implemented (mock only) | Core interface and infrastructure mock exist; no real model integration is connected. |
| Output validation | Planned | The API returns the mock response contract without additional output checks. |
| Observability | Planned | No tracing, metrics, or AI-specific telemetry is included. |
| Evals | Planned | No evaluation harness or quality dataset is included. |

All sample documents and responses are synthetic. The current implementation is a POC baseline with deterministic guardrails, not a production service for real users or data; deterministic guardrails are not complete protection.
