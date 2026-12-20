namespace AiPipeline.Core.Contracts;

public sealed record GuardrailDecision(
    bool Allowed,
    string SanitizedQuestion,
    IReadOnlyList<string> Violations,
    IReadOnlyList<string> MaskedTypes);
