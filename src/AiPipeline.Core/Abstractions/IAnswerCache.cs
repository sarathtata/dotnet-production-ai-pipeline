using AiPipeline.Core.Contracts;

namespace AiPipeline.Core.Abstractions;

public interface IAnswerCache
{
    bool TryGet(string sanitizedQuestion, out ChatResponse response);

    void Set(string sanitizedQuestion, ChatResponse response);

    CacheStats GetStats();
}
