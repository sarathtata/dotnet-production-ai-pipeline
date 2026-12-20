using AiPipeline.Core.Contracts;

namespace AiPipeline.Core.Validation;

public static class ChatRequestValidator
{
    public static bool IsValid(ChatRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return !string.IsNullOrWhiteSpace(request.Question);
    }
}
