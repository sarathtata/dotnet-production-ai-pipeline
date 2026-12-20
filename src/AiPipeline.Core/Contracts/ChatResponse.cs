namespace AiPipeline.Core.Contracts;

/// <summary>Represents a structured response returned by the chat model.</summary>
public sealed record ChatResponse(
    string Answer,
    IReadOnlyList<string> Citations,
    double Confidence,
    bool Cached,
    string Model,
    string RequestId);
