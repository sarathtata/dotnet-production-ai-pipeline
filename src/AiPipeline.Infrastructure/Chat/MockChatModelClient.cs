using AiPipeline.Core.Abstractions;
using AiPipeline.Core.Contracts;

namespace AiPipeline.Infrastructure.Chat;

public sealed class MockChatModelClient : IChatModelClient
{
    public Task<ChatResponse> GetResponseAsync(string question, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var response = new ChatResponse(
            $"Synthetic answer for: {question}",
            ["synthetic-profile.md#overview"],
            0.86,
            false,
            "mock",
            Guid.NewGuid().ToString("N"));

        return Task.FromResult(response);
    }
}
