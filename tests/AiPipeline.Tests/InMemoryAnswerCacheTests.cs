using AiPipeline.Core.Contracts;
using AiPipeline.Infrastructure.Caching;

namespace AiPipeline.Tests;

public sealed class InMemoryAnswerCacheTests
{
    [Fact]
    public void TryGet_NormalizesCaseAndWhitespace()
    {
        var cache = new InMemoryAnswerCache();
        var response = CreateResponse();

        Assert.False(cache.TryGet("What is the profile?", out _));
        cache.Set("What is the profile?", response);

        Assert.True(cache.TryGet("  WHAT\tis   the profile? ", out var cached));
        Assert.Equal(response, cached);
    }

    [Fact]
    public void TryGet_DifferentQuestionMissesAndStatsAreAccurate()
    {
        var cache = new InMemoryAnswerCache();
        cache.Set("Question one", CreateResponse());

        Assert.False(cache.TryGet("Question two", out _));
        Assert.Equal(new CacheStats(Hits: 0, Misses: 1, Entries: 1), cache.GetStats());
    }

    [Fact]
    public void TryGet_ExpiredEntryIsRemovedAndCountedAsMiss()
    {
        var now = DateTimeOffset.UtcNow;
        var cache = new InMemoryAnswerCache(TimeSpan.FromMinutes(1), () => now);
        cache.Set("Question", CreateResponse());
        now = now.AddMinutes(1);

        Assert.False(cache.TryGet("Question", out _));
        Assert.Equal(new CacheStats(Hits: 0, Misses: 1, Entries: 0), cache.GetStats());
    }

    private static ChatResponse CreateResponse()
    {
        return new ChatResponse("answer", ["citation"], 0.9, false, "mock", "request-id");
    }
}
