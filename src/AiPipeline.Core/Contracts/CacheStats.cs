namespace AiPipeline.Core.Contracts;

public sealed record CacheStats(long Hits, long Misses, int Entries);
