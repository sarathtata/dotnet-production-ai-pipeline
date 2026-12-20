using AiPipeline.Core.Contracts;

namespace AiPipeline.Core.Abstractions;

public interface IChatModelClient
{
    Task<ChatResponse> GetResponseAsync(string question, CancellationToken cancellationToken);
}
